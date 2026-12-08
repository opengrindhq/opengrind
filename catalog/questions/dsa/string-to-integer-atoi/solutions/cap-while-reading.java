class Solution {
    public int myAtoi(String s) {
        int i = 0, n = s.length();
        while (i < n && s.charAt(i) == ' ') i++;
        long sign = 1;
        if (i < n && (s.charAt(i) == '+' || s.charAt(i) == '-')) {
            if (s.charAt(i) == '-') sign = -1;
            i++;
        }
        long value = 0;
        while (i < n && s.charAt(i) >= '0' && s.charAt(i) <= '9') {
            // Capping at 2^31 keeps the value small and still gives the right clamp at the end.
            value = Math.min(value * 10 + (s.charAt(i) - '0'), 2147483648L);
            i++;
        }
        return (int) Math.max(-2147483648L, Math.min(sign * value, 2147483647L));
    }
}
