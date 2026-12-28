class Solution {
    public int[] closestPairSum(int[] arr, int x) {
        int n = arr.length;
        int[] best = null;
        int bestGap = Integer.MAX_VALUE;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = arr[i] + arr[j];
                int gap = Math.abs(total - x);
                if (gap < bestGap) {
                    bestGap = gap;
                    best = new int[] {arr[i], arr[j]};
                }
            }
        }
        return best;
    }
}
