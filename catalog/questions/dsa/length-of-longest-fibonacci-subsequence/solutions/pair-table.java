class Solution {
    public int lenLongestFibSubseq(int[] arr) {
        int n = arr.length;
        Map<Integer, Integer> position = new HashMap<>();
        for (int i = 0; i < n; i++) position.put(arr[i], i);
        // length[i][j]: the longest Fibonacci-like chain that ends with arr[i], arr[j], for i < j.
        int[][] length = new int[n][n];
        int best = 0;
        for (int j = 0; j < n; j++) {
            for (int i = 0; i < j; i++) {
                length[i][j] = 2;
                Integer k = position.get(arr[j] - arr[i]);
                if (k != null && k < i) {
                    length[i][j] = length[k][i] + 1;
                    best = Math.max(best, length[i][j]);
                }
            }
        }
        return best >= 3 ? best : 0;
    }
}
