class Solution {
    public long minimumCost(int[] nums) {
        int[] sorted = nums.clone();
        Arrays.sort(sorted);
        long target = sorted[nums.length / 2];
        long best = -1;
        for (long y : palindromesNear(target)) {
            long cost = 0;
            for (int x : nums) {
                long distance = Math.abs(x - y);
                cost += distance;
            }
            if (best < 0 || cost < best) best = cost;
        }
        return best;
    }

    // Always holds the nearest palindrome on each side of target, plus a few farther out that do no harm.
    private static List<Long> palindromesNear(long target) {
        long limit = 1000000000L;
        String digits = Long.toString(target);
        int length = digits.length();
        boolean odd = length % 2 == 1;
        long half = Long.parseLong(digits.substring(0, (length + 1) / 2));
        long p10 = 1;
        for (int i = 1; i < length; i++) p10 *= 10;
        // The palindromes where the number of digits changes: 99, 999 and 1001 for a target of three digits.
        Set<Long> found = new TreeSet<>(Arrays.asList(p10 - 1, p10 * 10 - 1, p10 * 10 + 1));
        for (long h = half - 1; h <= half + 1; h++) {
            if (h <= 0) continue;
            String front = Long.toString(h);
            String back = new StringBuilder(odd ? front.substring(0, front.length() - 1) : front).reverse().toString();
            long palindrome = Long.parseLong(front + back);
            found.add(palindrome);
        }
        List<Long> result = new ArrayList<>();
        for (long c : found) {
            if (c >= 1 && c < limit) result.add(c);
        }
        return result;
    }
}
