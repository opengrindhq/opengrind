class Solution {
    public long countPairs(int[] nums, int k) {
        // Only the part of each number that it shares with k decides whether a pair works.
        Map<Integer, Long> counts = new HashMap<>();
        for (int x : nums) {
            int shared = gcd(x, k);
            counts.merge(shared, 1L, Long::sum);
        }

        List<Map.Entry<Integer, Long>> groups = new ArrayList<>(counts.entrySet());
        long total = 0;
        for (int a = 0; a < groups.size(); a++) {
            long g1 = groups.get(a).getKey(), c1 = groups.get(a).getValue();
            for (int b = a; b < groups.size(); b++) {
                long g2 = groups.get(b).getKey(), c2 = groups.get(b).getValue();
                long product = g1 * g2;
                long pairs = 0;
                if (product % k == 0) {
                    pairs = a == b ? c1 * (c1 - 1) / 2 : c1 * c2;
                }
                total += pairs;
            }
        }
        return total;
    }

    private static int gcd(int a, int b) {
        while (b != 0) {
            int rest = a % b;
            a = b;
            b = rest;
        }
        return a;
    }
}
