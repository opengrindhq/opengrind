class Solution {
    public int minSpecialSum(int[] arr) {
        int n = arr.length;
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < n; i++) {
            int first = 0;
            for (int j = 0; j <= i; j++) first += arr[j];
            int second = 0;
            // Starts at i, not i + 1: arr[i] is in both parts.
            for (int j = i; j < n; j++) second += arr[j];
            int special = first + second;
            best = Math.min(best, special);
        }
        return best;
    }
}
