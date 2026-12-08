class Solution {
    public long countPairs(int[] nums, int k) {
        Map<Integer, Long> counts = new HashMap<>();
        for (int x : nums) {
            counts.merge(gcd(x, k), 1L, Long::sum);
        }
        List<Integer> keys = new ArrayList<>(counts.keySet());
        long total = 0;
        for (int a = 0; a < keys.size(); a++) {
            long g1 = keys.get(a);
            long c1 = counts.get(keys.get(a));
            if ((g1 * g1) % k == 0) total += c1 * (c1 - 1) / 2;
            for (int b = a + 1; b < keys.size(); b++) {
                long g2 = keys.get(b);
                long c2 = counts.get(keys.get(b));
                if ((g1 * g2) % k == 0) total += c1 * c2;
            }
        }
        return total;
    }

    private static int gcd(int a, int b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
