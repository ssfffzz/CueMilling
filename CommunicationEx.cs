using Modbus.Device;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 球杆雕铣机
{
    public static class CommunicationEx
    {
        public static IModbusMaster modbusMaster;
        public static SerialPort serialPort;
        public static bool[] coilStatus;

        #region 初始化串口
        public static void InitializeModbus()
        {
            Thread.Sleep(100);
            // 初始化串口设置
            serialPort = new SerialPort("COM5");
            serialPort.BaudRate = 9600;
            serialPort.Parity = Parity.None;//Odd在英文中表示奇数,Even则表示偶数
            serialPort.StopBits = StopBits.One;
            serialPort.DataBits = 8;
            serialPort.Open();

            // 创建 Modbus 主站
            modbusMaster = ModbusSerialMaster.CreateRtu(serialPort);
            modbusMaster.Transport.ReadTimeout = 1000; // 设置读超时时间

            // 其他初始化操作，如设置从站地址等
            modbusMaster.Transport.Retries = 3; // 设置重试次数
            modbusMaster.Transport.WaitToRetryMilliseconds = 50; // 设置重试间隔
        }
        #endregion

        #region  03功能码 读保持寄存器
        /// <summary>
        /// ReadHoldingRegisters 读取AO的值,读保持寄存器
        /// </summary>
        /// <param name="node">从站地址</param>
        /// <param name="adress">起始寄存器地址</param>
        /// <param name="number">读取的寄存器数量</param>
        public static void ReadHoldingRegisters(byte node, ushort adress, ushort number)
        {

            try
            {
                byte slaveAddress = node; // 从站地址
                ushort startAddress = adress; // 起始寄存器地址
                ushort numberOfPoints = number; // 读取的寄存器数量

                ushort[] data = modbusMaster.ReadHoldingRegisters(slaveAddress, startAddress, numberOfPoints);

                // 将读取到的数据显示在文本框中
                //txtResult.Text = string.Join(", ", data);
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取失败：" + ex.Message);
            }
        }
        #endregion

        #region 05功能码 写单线圈
        /// <summary>
        /// 写线圈到PLC,WriteSingleCoil 写入值到DO
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="address">线圈地址</param>
        /// <param name="valueToWrite">写入的值</param>
        public static void RTU_WRIT_ACT(byte slaveAddress, ushort address, bool valueToWrite)
        {
            try
            {

                modbusMaster.WriteSingleCoil(slaveAddress, address, valueToWrite);

                //MessageBox.Show("写入成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show("写入失败：" + ex.Message);
            }
        }
        #endregion


        /// <summary>
        /// RTU写单个Int16,06功能码 写单个保持寄存器
        /// </summary>
        /// <param name="NODE"></param>
        /// <param name="ADRESS"></param>
        /// <param name="VALUE"></param>
        public static void RTU_W_INT16(byte NODE, ushort ADRESS, Int16 VALUE)
        {
            try
            {
                ushort valueToWrite = Convert.ToUInt16(VALUE);
                modbusMaster.WriteSingleRegister(NODE, ADRESS, valueToWrite);

            }
            catch { }

        }

        #region 01功能码 读多个线圈
        //ReadCoils 读取DO的状态
        public static bool[] ReadCoils(byte node, ushort adress, ushort number)
        {
            try
            {
                byte slaveAddress = node; // 从站地址
                ushort startAddress = adress; // 起始线圈地址
                ushort numberOfPoints = number; // 读取的线圈数量

                coilStatus = modbusMaster.ReadCoils(slaveAddress, startAddress, numberOfPoints);

                // 将读取到的线圈状态显示在文本框中
                //txtResult.Text = string.Join(", ", coilStatus);
            }
            catch
            {

            }
            return coilStatus;
        }
        #endregion

        /// <summary>
        /// RTU写单个FLOAT
        /// </summary>
        /// <param name="NODE"></param>
        /// <param name="ADRESS"></param>
        /// <param name="VALUE"></param>
        public static void RTU_W_FLOAT(byte NODE, ushort ADRESS, float VALUE)
        {
            try
            {
                ushort[] ushorts = new ushort[2]; //创建大小为2的数组
                ushort LOWVALUE = BitConverter.ToUInt16(BitConverter.GetBytes(VALUE), 2);//获取低位
                ushort HIGHVALUE = BitConverter.ToUInt16(BitConverter.GetBytes(VALUE), 0);//获取高位
                ushorts = 数据排列写(0, LOWVALUE, HIGHVALUE);
                modbusMaster.WriteMultipleRegisters(NODE, ADRESS, ushorts);

            }
            catch { }
        }

        /// <summary>
        /// RTU写单个INT32
        /// </summary>
        /// <param name="NODE"></param>
        /// <param name="ADRESS"></param>
        /// <param name="VALUE"></param>
        public static void RTU_W_INT32(byte NODE, ushort ADRESS, Int32 VALUE)
        {
            try
            {
                ushort[] ushorts = new ushort[2]; //创建大小为2的数组
                ushort LOWVALUE = BitConverter.ToUInt16(BitConverter.GetBytes(VALUE), 2);//获取低位
                ushort HIGHVALUE = BitConverter.ToUInt16(BitConverter.GetBytes(VALUE), 0);//获取高位
                ushorts = 数据排列写(0, LOWVALUE, HIGHVALUE);
                modbusMaster.WriteMultipleRegisters(NODE, ADRESS, ushorts);

            }
            catch
            {

            }

        }

        /// <summary>
        /// RTU写1个动作单个
        /// </summary>
        /// <param name="NODE"></站点>
        /// <param name="ADRESS"></起始地址>
        /// <param name="VALUE"></数值>
        /// <param name="TYPE"></数据类型 0 BOOL  1 int_16  2 float  3 int_32>
        public static void RTU_WRIT_ACT(byte NODE, ushort ADRESS, string VALUE, byte TYPE)
        {
            //类型 0 BOOL  1 int_16  2 float  3 int_32
            try
            {
                switch (TYPE)
                {

                    case 0:
                        try
                        {
                            bool AA = Convert.ToBoolean(VALUE);
                            RTU_WRIT_ACT(NODE, ADRESS, AA);//发送线圈值
                        }
                        catch { }

                        break;
                    case 1:
                        try
                        {
                            Int16 AA = Convert.ToInt16(VALUE);
                            RTU_W_INT16(NODE, ADRESS, AA);//发送Int16
                        }
                        catch { }
                        break;
                    case 2:
                        try
                        {
                            float AA = Convert.ToSingle(VALUE);
                            RTU_W_FLOAT(NODE, ADRESS, AA);//发送浮点数据
                        }
                        catch { }
                        break;
                    case 3:
                        try
                        {
                            Int32 AA = Convert.ToInt32(VALUE);
                            RTU_W_INT32(NODE, ADRESS, AA);//发送浮点数据
                        }
                        catch { }
                        break;

                    default:
                        break;

                }

            }
            catch
            {
                MessageBox.Show("发送失败");
            }

        }

        /// <summary>
        /// RTU读动作
        /// </summary>
        /// <param name="NODE"></站点>
        /// <param name="ADRESS"></起始地址>
        /// <param name="TYPE"></数据类型 0 BOOL  1 int_16  2 float  3 int_32>
        public static string RTU_READ_ACT(byte NODE, ushort ADRESS, byte TYPE)
        {
            string AA = "";
            try
            {
                switch (TYPE)
                {

                    case 0:
                        AA = Convert.ToString(RTU_R_BOOL(NODE, ADRESS));
                        break;
                    case 1:
                        AA = Convert.ToString(RTU_R_INT16(NODE, ADRESS));
                        break;
                    case 2:
                        AA = Convert.ToString(RTU_R_FLOAT(NODE, ADRESS));
                        break;
                    case 3:
                        AA = Convert.ToString(RTU_R_INT32(NODE, ADRESS));
                        break;

                    default:
                        break;

                }
            }
            catch
            {
                AA = "读取数据错误";
            }
            return AA;
        }

        /// <summary>
        /// RTU读单个线圈
        /// </summary>
        /// <param name="NODE"></站点>
        /// <param name="ADRESS"></地址>
        /// <param name="NUMES"></数量>
        /// <returns></BOOL>
        public static bool RTU_R_BOOL(byte NODE, ushort ADRESS)
        {
            bool[] AA = new bool[1];//创建数组
            try
            {
                AA = modbusMaster.ReadCoils(NODE, ADRESS, 1);
                //rTU_STATE = true;
            }
            catch
            {/*啥都没有错了不管*/
                //rTU_STATE = false;
            }
            return AA[0];
        }


        /// <summary>
        /// RTU读单个IN16
        /// </summary>
        /// <param name="NODE"></站点>
        /// <param name="ADRESS"></地址>
        /// <param name="NUMES"></数量>
        /// <returns></INT>
        public static int RTU_R_INT16(byte NODE, ushort ADRESS)
        {
            int AA = 0;//创建数组
            try
            {
                ushort[] BB = modbusMaster.ReadHoldingRegisters(NODE, ADRESS, 1);
                AA = Convert.ToInt16(BB[0]);
                //rTU_STATE = true;

            }
            catch
            {/*啥都没有错了不管*/
                //rTU_STATE = false;
            }
            return AA;
        }

        /// <summary>
        /// RTU读单个浮点数
        /// </summary>
        /// <param name="NODE"></param>
        /// <param name="ADRESS"></param>
        /// <param name="NUMES"></param>
        /// <returns></returns>
        public static float RTU_R_FLOAT(byte NODE, ushort ADRESS)
        {
            float AA = 0f;
            try
            {
                Thread.Sleep(200);
                ushort[] BB = modbusMaster.ReadHoldingRegisters(NODE, ADRESS, 2);
                byte[] CC = 数据排列(0, BB[0], BB[1]);
                AA = Convert.ToSingle(CC);
                //rTU_STATE = true;
            }
            catch
            {/*啥都没有错了不管*/
                //rTU_STATE = false;
            }
            return AA;

        }

        /// <summary>
        /// RTU_读单个32位整数
        /// </summary>
        /// <param name="NODE"></param>
        /// <param name="ADRESS"></param>
        /// <returns></returns>
        public static Int32 RTU_R_INT32(byte NODE, ushort ADRESS)
        {
            Int32 AA = 0;
            try
            {
                ushort[] BB = modbusMaster.ReadHoldingRegisters(NODE, ADRESS, 2);
                byte[] CC = 数据排列(0, BB[0], BB[1]);
                AA = BitConverter.ToInt32(CC, 0);
                //rTU_STATE = true;
            }
            catch
            {/*啥都没有错了不管*/
                //rTU_STATE = false;
            }
            return AA;

        }



        public static byte[] 数据排列(byte 顺序, ushort 低位, ushort 高位)
        {
            byte[] A1 = BitConverter.GetBytes(低位);
            byte[] A2 = BitConverter.GetBytes(高位);
            byte[] A3 = new byte[4];
            switch (顺序)
            {
                case 0:
                    //1234
                    A3[0] = A1[0];
                    A3[1] = A1[1];
                    A3[2] = A2[0];
                    A3[3] = A2[1];
                    break;
                case 1:
                    //2143
                    A3[0] = A1[1];
                    A3[1] = A1[0];
                    A3[2] = A2[1];
                    A3[3] = A2[0];
                    break;
                case 2:
                    //3412
                    A3[0] = A2[0];
                    A3[1] = A2[1];
                    A3[2] = A1[0];
                    A3[3] = A1[1];
                    break;
                case 3:
                    //4321
                    A3[0] = A2[1];
                    A3[1] = A2[0];
                    A3[2] = A1[1];
                    A3[3] = A1[0];
                    break;
                default:
                    break;

            }
            return A3;

        }

        public static ushort[] 数据排列写(byte 顺序, ushort 低位, ushort 高位)
        {
            ushort[] U3 = new ushort[2];
            byte[] A1 = BitConverter.GetBytes(高位);
            byte[] A2 = BitConverter.GetBytes(低位);
            byte[] A3 = new byte[4];
            switch (顺序)
            {
                case 0:
                    //1234
                    A3[0] = A1[0];
                    A3[1] = A1[1];
                    A3[2] = A2[0];
                    A3[3] = A2[1];
                    break;
                case 1:
                    //2143
                    A3[0] = A1[1];
                    A3[1] = A1[0];
                    A3[2] = A2[1];
                    A3[3] = A2[0];
                    break;
                case 2:
                    //3412
                    A3[0] = A2[0];
                    A3[1] = A2[1];
                    A3[2] = A1[0];
                    A3[3] = A1[1];
                    break;
                case 3:
                    //4321
                    A3[0] = A2[1];
                    A3[1] = A2[0];
                    A3[2] = A1[1];
                    A3[3] = A1[0];
                    break;
                default:
                    break;

            }
            U3[0] = BitConverter.ToUInt16(A3, 0);
            U3[1] = BitConverter.ToUInt16(A3, 2);
            return U3;
        }
    }
}
