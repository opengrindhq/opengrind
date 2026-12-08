class Solution {
    public long minimumCost(int[] nums) {
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        long target = sorted[nums.length / 2];
        long best = -1;
        for (long y : palindromesNear(target)) {
            long cost = 0;
            for (int x : nums) cost += Math.abs(x - y);
            if (best < 0 || cost < best) best = cost;
        }
        return best;
    }

    private static List<Long> palindromesNear(long x) {
        long limit = 1000000000L;
        String s = Long.toString(x);
        int length = s.length();
        boolean odd = length % 2 == 1;
        long half = Long.parseLong(s.substring(0, (length + 1) / 2));
        long p10 = 1;
        for (int i = 1; i < length; i++) p10 *= 10;
        Set<Long> found = new HashSet<>(Arrays.asList(p10 - 1, p10 * 10 - 1, p10 * 10 + 1));
        for (long h = half - 1; h <= half + 1; h++) {
            if (h <= 0) continue;
            String t = Long.toString(h);
            String mirror = new StringBuilder(odd ? t.substring(0, t.length() - 1) : t).reverse().toString();
            found.add(Long.parseLong(t + mirror));
        }
        List<Long> result = new ArrayList<>();
        for (long c : found) {
            if (c >= 1 && c < limit) result.add(c);
        }
        return result;
    }
}
