class Solution {
    public String largestEvenAfterSwap(String s) {
        int n = s.length();
        int last = s.charAt(n - 1) - '0';
        int target = -1;
        // The last digit lands at target, so the earliest position it raises gives the largest number.
        for (int i = 0; i < n - 1 && target < 0; i++) {
            int digit = s.charAt(i) - '0';
            if (digit % 2 == 0 && digit < last) target = i;
        }
        // No position can be raised. Lower the rightmost one, which costs the least.
        for (int i = n - 2; target < 0 && i >= 0; i--) {
            int digit = s.charAt(i) - '0';
            if (digit % 2 == 0) target = i;
        }
        if (target < 0) return "-1";
        char[] chars = s.toCharArray();
        char tmp = chars[target];
        chars[target] = chars[n - 1];
        chars[n - 1] = tmp;
        return new String(chars);
    }
}
