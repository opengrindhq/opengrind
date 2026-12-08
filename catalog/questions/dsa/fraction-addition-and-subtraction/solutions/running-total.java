class Solution {
    public String fractionAddition(String expression) {
        long num = 0, den = 1;
        java.util.regex.Matcher m = java.util.regex.Pattern.compile("([+-]?)(\\d+)/(\\d+)").matcher(expression);
        while (m.find()) {
            long n = Long.parseLong(m.group(2)) * (m.group(1).equals("-") ? -1 : 1);
            long d = Long.parseLong(m.group(3));
            num = num * d + n * den;
            den *= d;
            long g = gcd(Math.abs(num), den);
            num /= g;
            den /= g;
        }
        return num + "/" + den;
    }

    private static long gcd(long a, long b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
