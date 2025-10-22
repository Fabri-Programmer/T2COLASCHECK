using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace T2COLAS
{
    internal class Clase
    {
        Nodo pri = null;
        Nodo ulti = null;

        public void encolar(double valor)
        {
            Nodo nuevo = new Nodo();
            nuevo.Num = valor;

            Nodo Validacion = pri;

            while (Validacion != null)
            {
                if (Validacion.Num == valor)
                {
                    MessageBox.Show("Ya existe, ingresa otro dato");
                    return;
                }
                Validacion = Validacion.Sgt;
            }


            if (pri == null)
            {
                pri = nuevo;
                ulti = nuevo;
                ulti.Sgt = null;
            }
            else
            {
                ulti.Sgt = nuevo;
                ulti = nuevo;
                ulti.Sgt = null;
            }
        }

        public void desencolar()
        {
            if(pri == null)
            {
                MessageBox.Show("No hay valores para eliminar");
            }
            else
            {
                pri = pri.Sgt;
            }
        }


        public void Lista(ListBox lista)
        {
            Nodo actualizar = pri;

            while(actualizar != null)
            {
                lista.Items.Add(actualizar.Num);
                actualizar = actualizar.Sgt;
            }
        }

        public void modificar(double valor1, double valor2)
        {
            Nodo actualizar = pri;

            Nodo Validacion = pri;
            while (Validacion != null)
            {
                if (Validacion.Num == valor2)
                {
                    MessageBox.Show("Ya existe, ingresa otro dato");
                    return;
                }
                Validacion = Validacion.Sgt;
            }

            while (actualizar != null)
            {
                if(actualizar.Num == valor1)
                {
                    actualizar.Num = valor2;
                }
                actualizar = actualizar.Sgt;
            }
        }

        public void cont()
        {
            Nodo Actualizar = pri;
            int cont = 0;
            while (Actualizar != null)
            {
                cont++;
                Actualizar = Actualizar.Sgt;
            }
            MessageBox.Show($"Valores encontrados: {cont} ");
        }
    }
}
