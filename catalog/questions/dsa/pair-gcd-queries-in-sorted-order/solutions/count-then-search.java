class Solution {
    public int[] gcdValues(int[] nums, long[] queries) {
        int top = 0;
        for (int x : nums) top = Math.max(top, x);
        long[] count = new long[top + 1];
        for (int x : nums) count[x]++;
        long[] exact = new long[top + 1];
        for (int g = top; g >= 1; g--) {
            long together = 0;
            for (int m = g; m <= top; m += g) together += count[m];
            exact[g] = together * (together - 1) / 2;
            for (int m = 2 * g; m <= top; m += g) exact[g] -= exact[m];
        }
        long[] running = new long[top + 1];
        for (int g = 1; g <= top; g++) running[g] = running[g - 1] + exact[g];
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int lo = 0, hi = top;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (running[mid] > queries[i]) hi = mid; else lo = mid + 1;
            }
            answer[i] = lo;
        }
        return answer;
    }
}
