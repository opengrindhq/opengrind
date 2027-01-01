class Solution {
    public int countBalancedWays(int[] nums1, int[] nums2) {
        long MOD = 1000000007L;
        Map<Integer, Long> ways = new HashMap<>();  // difference -> how many splits ending at the last index have it
        long total = 0;
        for (int i = 0; i < nums1.length; i++) {
            int a = nums1[i], c = nums2[i];
            Map<Integer, Long> nxt = new HashMap<>();
            // A new range starts here: take a alone, or c alone.
            nxt.merge(a, 1L, (x, y) -> (x + y) % MOD);
            nxt.merge(-c, 1L, (x, y) -> (x + y) % MOD);
            // Every split that ended one index earlier goes on, both ways.
            for (Map.Entry<Integer, Long> entry : ways.entrySet()) {
                int diff = entry.getKey();
                long count = entry.getValue();
                int up = diff + a, down = diff - c;
                nxt.merge(up, count, (x, y) -> (x + y) % MOD);
                nxt.merge(down, count, (x, y) -> (x + y) % MOD);
            }
            ways = nxt;
            long good = ways.getOrDefault(0, 0L);
            total = (total + good) % MOD;
        }
        return (int) total;
    }
}
