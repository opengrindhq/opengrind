class Solution {
    public int myAtoi(String s) {
        int i = 0, n = s.length();
        while (i < n && s.charAt(i) == ' ') i++;
        long sign = 1;
        if (i < n && (s.charAt(i) == '+' || s.charAt(i) == '-')) {
            if (s.charAt(i) == '-') sign = -1;
            i++;
        }
        final long cap = 2147483648L;
        long value = 0;
        while (i < n && s.charAt(i) >= '0' && s.charAt(i) <= '9') {
            long digit = s.charAt(i) - '0';
            long grown = value * 10 + digit;
            // Past the cap the answer is settled, so the exact number no longer matters.
            value = Math.min(grown, cap);
            i++;
        }
        long answer = Math.max(-cap, Math.min(sign * value, cap - 1));
        return (int) answer;
    }
}
