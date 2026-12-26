class Solution {
    public int[] decrypt(int[] code, int k) {
        int n = code.length;
        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            int total = 0;
            if (k > 0) {
                for (int j = 1; j <= k; j++) total += code[(i + j) % n];
            } else {
                // Add n first, so the position never goes below zero.
                for (int j = 1; j <= -k; j++) total += code[(i - j + n) % n];
            }
            result[i] = total;
        }
        return result;
    }
}
