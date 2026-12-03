using System.IO.Compression;

public class MyButton2
{
    public event EventHandler Clicked;

    public void Click1()
    {
        var tempClicked = Clicked;
        if (tempClicked != null)
        {
            tempClicked(this, null);
        }
    }

    public void Click2()
    {
        Clicked?.Invoke(this, null);
    }
}