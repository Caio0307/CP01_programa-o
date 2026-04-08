
//NOME: Caio Alimento
//RM: 569971
using UnityEngine;

public class MonstrosElementais : MonoBehaviour
{
    // Variaveis de escolha do jogador
    [Header("ESCOLHA SEU MONSTRO ANTES DE COMEÇAR A JOGAR")]
    [SerializeField] private bool MonstroPedra;
    [SerializeField]  private bool MonstroAgua;
    [SerializeField] private bool MonstroFogo;
    //variavel de controle do jogo
    bool jogando;

    //VARIAVEIS DE ESCOLHA DA CPU
    bool Escolha_MonstroPedraCPU;// 1 
    bool Escolha_MonstroAguaCPU;// 2 
    bool Escolha_MonstroFogoCPU;//3
    int Escolha_CPU;

    // VARIAVEIS DE PONTOS/PLACAR

    int PontosJogador= 0;
    int PontosCPU = 0 ;





    void Start()
    {//VERIFICANDO SE O JOGADOR ESCOLHEU UM MONSTRO CORRETAMENTE 
        print("Monstro selecionado");
        if(MonstroAgua || MonstroPedra || MonstroFogo)
        {
            jogando = true;
        }
    }

    
    void Update()
    {
       // SE O JOGADOR ESCOLHEU CORRETAMENTE
        if(Input.anyKeyDown && jogando)
        {
          
            //CPU ESCOLHENDO O MONSTRO
            Escolha_CPU = Random.Range(1, 4); 
           //SE ESCOLHER 1 
            if(Escolha_CPU == 1)
            {
                // ESCOLHEU MONSTRO PEDRA
                Escolha_MonstroPedraCPU = true;
                print("INIMIGO ESCOLHEU MONSTRO DE PEDRA");
             
            }
            //SE ESCOLHER 2
            else if(Escolha_CPU == 2)
            {
                //ESCOLHEU MONSTRO AGUA
                Escolha_MonstroAguaCPU = true;
                print("INIMIGO ESCOLHEU MONSTRO DE AGUA");
               
            }
            //SE ESCOLHER 3
            else if(Escolha_CPU == 3)
            {
                //ESCOLHEU MONSTRO FOGO
                Escolha_MonstroFogoCPU = true;
                print("INIMIGO ESCOLHEU MONSTRO DE FOGO");
               
            }
        
           
          //VERIFICANDO CASO DE EMPATE  
            if(MonstroPedra && Escolha_MonstroPedraCPU)// SE OS DOIS ESCOLHEREM MONSTRO PEDRA
            {
                print("RODADA DE EMPATE");
                print("JOGUE NOVAMENTE");
                print("___________________________________");
                // REINICIA AS VARIAVEIS DE ESCOLHA DA CPU
                Escolha_MonstroPedraCPU = false;
                Escolha_MonstroAguaCPU = false;
                Escolha_MonstroFogoCPU = false;
                Escolha_CPU = 0;
                Escolha_CPU = Random.Range(1, 4);
            }
            if (MonstroAgua && Escolha_MonstroAguaCPU)// SE OS DOIS ESCOLHEREM MONSTRO AGUA
            {
                print("RODADA DE EMPATE");
                print("JOGUE NOVAMENTE");
                print("___________________________________");
                // REINICIA AS VARIAVEIS DE ESCOLHA DA CPU
                Escolha_MonstroPedraCPU = false;
                Escolha_MonstroAguaCPU = false;
                Escolha_MonstroFogoCPU = false;
                Escolha_CPU = 0;
                Escolha_CPU = Random.Range(1, 4);
               
            }
            if (MonstroFogo && Escolha_MonstroFogoCPU)// SE OS DOIS ESCOLHERE MONSTRO FOGO
            {
                print("RODADA DE EMPATE");
                print("JOGUE NOVAMENTE");
                print("___________________________________");
                // REINICIA AS VARIAVEIS DE ESCOLHA DA CPU
                Escolha_MonstroPedraCPU = false;
                Escolha_MonstroAguaCPU = false;
                Escolha_MonstroFogoCPU = false;
                Escolha_CPU = 0;
                Escolha_CPU = Random.Range(1, 4);
            }

          // LUTA DE MONSTRO AGUA 
            if(MonstroAgua && Escolha_MonstroFogoCPU)
            {
                Escolha_MonstroPedraCPU = false;
                Escolha_MonstroAguaCPU = false;
                Escolha_MonstroFogoCPU = false;
                Escolha_CPU = 0;
                Escolha_CPU = Random.Range(1, 4);
                PontosJogador++;
                print("JOGADOR VENCEU A RODADA");

                print("PLACAR JOGADOR " + "[" + PontosJogador + "]" + " X " + "[" + PontosCPU + "]" + " CPU ");
                print("___________________________________");
            }
            else if(MonstroAgua && Escolha_MonstroPedraCPU)
            {
                Escolha_MonstroPedraCPU = false;
                Escolha_MonstroAguaCPU = false;
                Escolha_MonstroFogoCPU = false;
                Escolha_CPU = 0;
                Escolha_CPU = Random.Range(1, 4);
                PontosCPU++;  
                print("CPU VENCEU A RODADA");
               
                print("PLACAR JOGADOR " +  "[" + PontosJogador + "]" + " X " +"[" +  PontosCPU + "]"  + " CPU ");
                print("___________________________________");
            }
             
           
            // LUTA DE MONSTRO PEDRA
            if(MonstroPedra && Escolha_MonstroAguaCPU)
            {
                Escolha_MonstroPedraCPU = false;
                Escolha_MonstroAguaCPU = false;
                Escolha_MonstroFogoCPU = false;
                Escolha_CPU = 0;
                Escolha_CPU = Random.Range(1, 4);
                PontosJogador++;
                print("JOGADOR VENCEU A RODADA");

                print("PLACAR JOGADOR " + "[" + PontosJogador + "]" + " X " + "[" + PontosCPU + "]" + " CPU ");
                print("___________________________________");
            }
            else if(MonstroPedra && Escolha_MonstroFogoCPU)
            {
                Escolha_MonstroPedraCPU = false;
                Escolha_MonstroAguaCPU = false;
                Escolha_MonstroFogoCPU = false;
                Escolha_CPU = 0;
                Escolha_CPU = Random.Range(1, 4);
                PontosCPU++;
                print("CPU VENCEU A RODADA");

                print("PLACAR JOGADOR " + "[" + PontosJogador + "]" + " X " + "[" + PontosCPU + "]" + " CPU ");
                print("___________________________________");
            }

            //LUTA DE MONSTRO FOGO
            if (MonstroFogo && Escolha_MonstroPedraCPU)
            {
                Escolha_MonstroPedraCPU = false;
                Escolha_MonstroAguaCPU = false;
                Escolha_MonstroFogoCPU = false;
                Escolha_CPU = 0;
                Escolha_CPU = Random.Range(1, 4);
                PontosJogador++;
                print("JOGADOR VENCEU A RODADA");

                print("PLACAR JOGADOR " + "[" + PontosJogador + "]" + " X " + "[" + PontosCPU + "]" + " CPU ");
                print("___________________________________");
            }
            else if(MonstroFogo && Escolha_MonstroAguaCPU)
            {
                Escolha_MonstroPedraCPU = false;
                Escolha_MonstroAguaCPU = false;
                Escolha_MonstroFogoCPU = false;
                Escolha_CPU = 0;
                Escolha_CPU = Random.Range(1, 4);
                PontosCPU++;
                print("CPU VENCEU A RODADA");

                print("PLACAR JOGADOR " + "[" + PontosJogador + "]" + " X " + "[" + PontosCPU + "]" + " CPU ");
                print("___________________________________");
            }

            if(PontosJogador >= 3 || PontosCPU >= 3)
            {

             
                print("FIM DE JOGO");
                
                if (PontosJogador >= 3)
                {
                    print("JOGADOR VENCEU");
                }
                else if (PontosCPU >= 3)
                {
                    print("CPU VENCEU!");
                }
                jogando = false;

            }

        }









    }
}
