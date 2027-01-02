class Solution {
    public int minChanges(int[] nums, int k) {
        // V is the smallest power of two above every value, 1024 at most: no XOR of the values reaches it.
        int top = 0;
        for (int value : nums) top = Math.max(top, value);
        int V = 1;
        while (V < 1024 && V <= top) V *= 2;
        final int INF = 1000000000;
        int n = nums.length;
        int[] dp = new int[V];
        Arrays.fill(dp, INF);
        dp[0] = 0;
        for (int j = 0; j < k; j++) {
            int[] cnt = new int[V];
            List<Integer> present = new ArrayList<>();
            int size = 0;
            for (int i = j; i < n; i += k) {
                size++;
                if (cnt[nums[i]]++ == 0) present.add(nums[i]);
            }
            int cheapest = Integer.MAX_VALUE;
            for (int d : dp) cheapest = Math.min(cheapest, d);
            // A value no position in the group holds costs size; the cheapest state covers every value not present.
            int cost = size;
            int[] fresh = new int[V];
            Arrays.fill(fresh, cheapest + cost);
            for (int v : present) {
                cost = size - cnt[v];
                for (int x = 0; x < V; x++) fresh[x] = Math.min(fresh[x], dp[x ^ v] + cost);
            }
            dp = fresh;
        }
        return dp[0];
    }
}
