using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalWork__13
{
    static class VisualArray
    {
        /// <summary>
        /// Метод для создания таблицы по аказанному размеру матрицы
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="matrix"></param>
        /// <returns></returns>
        public static DataTable ToDataTable<T>(this T[,] matrix)
        {
            var res = new DataTable();
            for (int i = 0; i < matrix.GetLength(1); i++)
            {
                res.Columns.Add("col" + (i + 1), typeof(T));
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                var row = res.NewRow();

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    row[j] = matrix[i, j];
                }

                res.Rows.Add(row);
            }

            return res;
        }

        public static int CalcFunction(int[,] matr)
        {
            for (int j = 0; j < matr.GetLength(1); j++)
            {
                bool allOdd = true;
                for (int i = 0; i < matr.GetLength(0); i++)
                {
                    if (matr[i, j] % 2 == 0)
                    {
                        allOdd = false;
                        break;
                    }
                }
                if (allOdd == true)
                {
                    return j;
                }
            }
            return -1;
        }
    }
}