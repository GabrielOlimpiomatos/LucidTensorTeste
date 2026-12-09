using LucidTensor.Core;
namespace LucidTensor.UI.Models;

public sealed class Linear1d : Module
{
    public Tensor Weight {get;}
    public Tensor Bias {get;}

    public Linear1d(){

        Weight = RegisterParameter(nameof(Weight),Tensor.Scalar(0.1f));
        Bias   = RegisterParameter(nameof(Bias),Tensor.Scalar(0.1f));
    }
    public Tensor Forward(Tensor input){
        return Weight * input + Bias;
    }
    
}