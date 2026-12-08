class Solution {
    public long countEqualDigitSumPairs(int[] nums) {
        Map<Integer, Integer> seen = new HashMap<>();
        long pairs = 0;
        for (int x : nums) {
            int s = 0;
            for (int y = x; y > 0; y /= 10) s += y % 10;
            int before = seen.getOrDefault(s, 0);
            pairs += before;
            seen.put(s, before + 1);
        }
        return pairs > 0 ? pairs : -1;
    }
}
