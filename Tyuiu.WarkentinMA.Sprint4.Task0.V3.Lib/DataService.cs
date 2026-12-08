using System.Xml.Serialization;
using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.WarkentinMA.Sprint4.Task0.V3.Lib
{
    public class DataService : ISprint4Task0V3
    {
        public int GetMultOddArrEl(int[] array)
        {
            int x = 1;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] % 2 != 0)
                {
                    x *= array[i];
                }
            }
            return x;
        }
    }
}
