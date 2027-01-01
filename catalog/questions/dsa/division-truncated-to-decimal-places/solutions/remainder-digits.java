class Solution {
    public String divideTruncated(int x, int y, int n) {
        long a = Math.abs((long) x), b = Math.abs((long) y);
        long whole = a / b, first = a % b;
        long rem = first;
        StringBuilder digits = new StringBuilder();
        for (int i = 0; i < n; i++) {
            long tens = rem * 10;
            long digit = tens / b;
            long used = digit * b;
            rem = tens - used;
            digits.append((char) ('0' + digit));
        }
        boolean isZero = whole == 0 && digits.toString().chars().allMatch(c -> c == '0');
        String sign = ((x < 0) != (y < 0) && !isZero) ? "-" : "";
        return sign + whole + "." + digits;
    }
}
