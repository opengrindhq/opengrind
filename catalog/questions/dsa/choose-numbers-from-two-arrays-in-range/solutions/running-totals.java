class Solution {
    public int countBalancedWays(int[] nums1, int[] nums2) {
        long MOD = 1000000007L;
        Map<Integer, Long> ways = new HashMap<>();
        long total = 0;
        for (int i = 0; i < nums1.length; i++) {
            int a = nums1[i], c = nums2[i];
            Map<Integer, Long> nxt = new HashMap<>();
            for (Map.Entry<Integer, Long> e : ways.entrySet()) {
                int b = e.getKey();
                long w = e.getValue();
                nxt.merge(b + a, w, (x, y) -> (x + y) % MOD);
                nxt.merge(b - c, w, (x, y) -> (x + y) % MOD);
            }
            nxt.merge(a, 1L, (x, y) -> (x + y) % MOD);
            nxt.merge(-c, 1L, (x, y) -> (x + y) % MOD);
            ways = nxt;
            total = (total + ways.getOrDefault(0, 0L)) % MOD;
        }
        return (int) total;
    }
}
