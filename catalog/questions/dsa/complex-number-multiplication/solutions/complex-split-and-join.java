class Solution {
    public String complexNumberMultiply(String num1, String num2) {
        int[] x = parse(num1);
        int[] y = parse(num2);
        int a = x[0], b = x[1], c = y[0], d = y[1];
        return (a * c - b * d) + "+" + (a * d + b * c) + "i";
    }

    private int[] parse(String text) {
        int plus = text.indexOf('+');
        int real = Integer.parseInt(text.substring(0, plus));
        int imag = Integer.parseInt(text.substring(plus + 1, text.length() - 1));
        return new int[] {real, imag};
    }
}
