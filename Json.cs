using System;
using System.IO;
using UnityEngine;

[Serializable]
public class Json 
{
    
        private string caminho = "";

        public int vida = 10;
        public int[] posicao = new int[3];
        public string nome = "Jogador1";
        public Json()
        {
            caminho = Application.dataPath + "/Json/Save.txt";
        
        }

        public void Load()
        {

            try
            {

                string content = File.ReadAllText(caminho);
                Json p = JsonUtility.FromJson<Json>(content);

                //vida
                vida = p.vida;
                

            }
            catch (Exception e)
            {
                Debug.LogError("Arquivo não existe, criando novo arquivo");
                Save();
            }

        }

        public void Save()
        {
            try
            {
                string content = JsonUtility.ToJson(this, true);
                File.WriteAllText(caminho, content);
            }
            catch (Exception e)
            {
                Debug.Log("ERRO AO SALVAR O ARQUIVO JSON: "+ e);
            }

        }

        [Serializable]
        public class TransformPeR
        {
            public Vector3 position;
            public Vector3 rotation;

        }



    
}
