class Solution {
    public long countEqualPairs(int[] code, int k) {
        long total = 0;
        int n = code.length;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < Math.min(n, i + k + 1); j++) {
                if (code[i] == code[j]) {
                    total++;
                }
            }
        }
        return total;
    }
}
