class Solution {
    public int minStabilityFactor(int[] nums, int maxC) {
        int n = nums.length;
        for (int limit = 0; limit <= n; limit++) {
            int length = limit + 1; // a good slice this long would be over the limit
            int count = 0;
            int last = -1; // index of the last entry changed
            for (int start = 0; start + length <= n; start++) {
                int end = start + length - 1;
                boolean broken = start <= last; // the window already holds a changed entry
                if (broken) continue;
                int shared = 0;
                for (int i = start; i <= end; i++) shared = gcd(shared, nums[i]);
                if (shared >= 2) {
                    last = end; // changing the last entry breaks the most later windows
                    count++;
                    if (count > maxC) break;
                }
            }
            if (count <= maxC) return limit;
        }
        return n;
    }

    private static int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
