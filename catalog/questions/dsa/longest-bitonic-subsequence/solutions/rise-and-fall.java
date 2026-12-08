class Solution {
    public int longestBitonicSubsequence(int[] arr) {
        int n = arr.length;
        int[] rise = new int[n];
        int[] fall = new int[n];
        for (int i = 0; i < n; i++) {
            rise[i] = 1;
            for (int j = 0; j < i; j++)
                if (arr[j] < arr[i]) rise[i] = Math.max(rise[i], rise[j] + 1);
        }
        for (int i = n - 1; i >= 0; i--) {
            fall[i] = 1;
            for (int j = i + 1; j < n; j++)
                if (arr[j] < arr[i]) fall[i] = Math.max(fall[i], fall[j] + 1);
        }
        int best = 0;
        for (int i = 0; i < n; i++) best = Math.max(best, rise[i] + fall[i] - 1);
        return best;
    }
}
