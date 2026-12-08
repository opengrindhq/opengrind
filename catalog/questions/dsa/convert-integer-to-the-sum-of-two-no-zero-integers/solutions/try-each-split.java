class Solution {
    public int[] getNoZeroIntegers(int n) {
        for (int a = 1; a < n; a++) {
            int b = n - a;
            if (String.valueOf(a).indexOf('0') < 0 && String.valueOf(b).indexOf('0') < 0) {
                return new int[]{a, b};
            }
        }
        // Unreachable for the constraints: every n in range has a zero-free split.
        return new int[]{0, 0};
    }
}
