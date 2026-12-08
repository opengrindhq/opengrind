class Solution {
    public int racecar(int target) {
        int[] best = new int[target + 1];
        for (int i = 1; i <= target; i++) {
            int k = 32 - Integer.numberOfLeadingZeros(i);
            if (i == (1 << k) - 1) {
                best[i] = k;
                continue;
            }
            best[i] = k + 1 + best[(1 << k) - 1 - i];
            for (int j = 0; j < k - 1; j++) {
                int back = (1 << (k - 1)) - (1 << j);
                best[i] = Math.min(best[i], k + j + 1 + best[i - back]);
            }
        }
        return best[target];
    }
}
