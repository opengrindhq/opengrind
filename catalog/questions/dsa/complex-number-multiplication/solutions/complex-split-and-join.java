class Solution {
    public String complexNumberMultiply(String num1, String num2) {
        int[] x = parts(num1);
        int[] y = parts(num2);
        int a = x[0], b = x[1], c = y[0], d = y[1];
        int ac = a * c;
        int ad = a * d;
        int bc = b * c;
        int bd = b * d; // carries i * i, which is -1
        int realSum = ac - bd;
        int imagSum = ad + bc;
        return realSum + "+" + imagSum + "i";
    }

    private int[] parts(String text) {
        int plus = text.indexOf('+');
        String realText = text.substring(0, plus);
        int real = Integer.parseInt(realText);
        String imagText = text.substring(plus + 1, text.length() - 1);
        int imag = Integer.parseInt(imagText);
        return new int[] {real, imag};
    }
}
