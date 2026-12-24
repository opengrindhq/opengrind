class Solution {
    public int maxTurbulenceSize(int[] arr) {
        int n = arr.length;
        int best = 1;
        for (int start = 0; start < n; start++) {
            int length = 1;
            for (int k = start; k < n - 1; k++) {
                int before = arr[k], now = arr[k + 1];
                if (before == now) break;
                boolean rising = before < now;
                // Two steps in the same direction in a row end the run.
                if (k > start && rising == (arr[k - 1] < before)) break;
                length++;
            }
            best = Math.max(best, length);
        }
        return best;
    }
}
