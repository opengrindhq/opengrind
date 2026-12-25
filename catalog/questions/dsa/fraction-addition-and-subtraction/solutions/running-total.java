class Solution {
    public String fractionAddition(String expression) {
        long totalTop = 0, totalBottom = 1;
        java.util.regex.Matcher m = java.util.regex.Pattern.compile("([+-]?)(\\d+)/(\\d+)").matcher(expression);
        while (m.find()) {
            long n = Long.parseLong(m.group(2)) * (m.group(1).equals("-") ? -1 : 1);
            long d = Long.parseLong(m.group(3));
            // The sum over one shared bottom, before it is reduced.
            long sumTop = totalTop * d + n * totalBottom;
            long sumBottom = totalBottom * d;
            long g = gcd(Math.abs(sumTop), sumBottom);
            totalTop = sumTop / g;
            totalBottom = sumBottom / g;
        }
        return totalTop + "/" + totalBottom;
    }

    private static long gcd(long a, long b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
