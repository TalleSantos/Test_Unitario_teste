namespace test_unitario;

public class UnitTest1
{
    [Fact]
    public void TestarSoma(){
        //arrange
        int a = 5;
        int b = 10;

        //act
        int resultado = Soma(a, b);

        //assert
        Assert.Equal(15, resultado);
    }

    [Theory]
     [InlineData(new int[] {1, 2, 3}, new int[] {2, 4, 6})]
    [InlineData(new int[] {4, 5}, new int[] {8, 10})]
    [InlineData(new int[] {7, 8}, new int[] {9, 85})]
    public void TestarDobrarValores(int[] listaEntrada, int[] listaDobrada){
        //arrange
        var entrada = listaEntrada;
        var dobrada = listaDobrada;

        //act
        var resultado = dobrarValores(entrada);

        //assert
        Assert.Equal(dobrada, resultado);
    }
    
    public int[] dobrarValores(int[] valores)
    {
        return valores.Select(x => x * 2).ToArray();
    }

    static int Soma(int a, int b)
    {
        return a + b;
    }
}