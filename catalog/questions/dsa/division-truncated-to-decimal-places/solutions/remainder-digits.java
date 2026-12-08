class Solution {
    public String divideTruncated(int x, int y, int n) {
        long a = Math.abs((long) x), b = Math.abs((long) y);
        long whole = a / b, rem = a % b;
        StringBuilder digits = new StringBuilder();
        for (int i = 0; i < n; i++) {
            rem *= 10;
            digits.append((char) ('0' + rem / b));
            rem %= b;
        }
        boolean isZero = whole == 0 && digits.toString().chars().allMatch(c -> c == '0');
        String sign = ((x < 0) != (y < 0) && !isZero) ? "-" : "";
        return sign + whole + "." + digits;
    }
}
