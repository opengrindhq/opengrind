class Solution {
    public int[] concatenatedDivisibility(int[] nums, int k) {
        int n = nums.length;
        int full = (1 << n) - 1;
        int[] pw = new int[n];
        for (int i = 0; i < n; i++) {
            int p = 1 % k;
            int digits = String.valueOf(nums[i]).length();
            for (int t = 0; t < digits; t++) p = p * 10 % k;
            pw[i] = p;
        }
        boolean[][] good = new boolean[full + 1][k];
        good[full][0] = true;
        for (int mask = full - 1; mask >= 0; mask--)
            for (int rem = 0; rem < k; rem++)
                for (int j = 0; j < n; j++) {
                    if ((mask >> j & 1) == 0 && good[mask | 1 << j][(rem * pw[j] + nums[j]) % k]) {
                        good[mask][rem] = true;
                        break;
                    }
                }
        if (!good[0][0]) return new int[0];
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(nums[a], nums[b]));
        int[] out = new int[n];
        int mask = 0, rem = 0;
        for (int s = 0; s < n; s++) {
            for (int j : order) {
                if ((mask >> j & 1) != 0) continue;
                int after = mask | 1 << j;
                int nr = (rem * pw[j] + nums[j]) % k;
                if (good[after][nr]) {
                    out[s] = nums[j];
                    mask = after;
                    rem = nr;
                    break;
                }
            }
        }
        return out;
    }
}
