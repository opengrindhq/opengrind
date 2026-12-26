class Solution {
    public long countPairs(int[] arr) {
        long total = 0;
        int n = arr.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                boolean matches = arr[i] == -arr[j];
                if (matches) total++;
            }
        }
        return total;
    }
}
