class Solution {
    public int lenLongestFibSubseq(int[] arr) {
        int n = arr.length;
        Map<Integer, Integer> position = new HashMap<>();
        for (int i = 0; i < n; i++) position.put(arr[i], i);
        // length[i][j]: the longest Fibonacci-like chain that ends with arr[i], arr[j], for i < j.
        int[][] length = new int[n][n];
        for (int[] row : length) Arrays.fill(row, 2);  // any two values start a chain
        int best = 0;
        for (int j = 0; j < n; j++) {
            for (int i = 0; i < j; i++) {
                int need = arr[j] - arr[i];  // the only value that can come before arr[i], arr[j]
                Integer k = position.get(need);
                if (k != null && k < i) {
                    int before = length[k][i];
                    length[i][j] = before + 1;
                    best = Math.max(best, length[i][j]);
                }
            }
        }
        return best >= 3 ? best : 0;
    }
}
