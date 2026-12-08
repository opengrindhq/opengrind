class Solution {
    public int[] countBuses(int[] stops) {
        int n = stops.length;
        int[] counts = stops.clone();
        for (int i = 1; i <= n; i++) {
            int here = counts[i - 1];
            for (int m = 2 * i; m <= n; m += i) counts[m - 1] -= here;
        }
        return counts;
    }
}
