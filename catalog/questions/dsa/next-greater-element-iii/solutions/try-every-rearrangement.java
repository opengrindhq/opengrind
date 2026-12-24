class Solution {
    private int count = 0;

    private void build(char[] digits, boolean[] used, int placed, long value, long[] made) {
        if (placed == digits.length) {
            made[count++] = value;
            return;
        }
        for (int k = 0; k < digits.length; k++) {
            if (used[k]) continue;
            used[k] = true;
            build(digits, used, placed + 1, value * 10 + (digits[k] - '0'), made);
            used[k] = false;
        }
    }

    public int nextGreaterElement(int n) {
        long limit = Integer.MAX_VALUE;
        char[] digits = Integer.toString(n).toCharArray();
        int total = 1;  // the number of arrangements: d factorial
        for (int k = 2; k <= digits.length; k++) total *= k;
        long[] made = new long[total];
        count = 0;
        build(digits, new boolean[digits.length], 0, 0, made);
        long best = -1;
        for (long value : made) {
            if (value > n && (best == -1 || value < best)) best = value;
        }
        if (best == -1 || best > limit) return -1;
        return (int) best;
    }
}
