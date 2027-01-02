class Solution {
    public long countEqualDigitSumPairs(int[] nums) {
        Map<Integer, Integer> seen = new HashMap<>();
        long pairs = 0;
        for (int number : nums) {
            int digitSum = addDigits(number);
            int before = seen.getOrDefault(digitSum, 0);
            pairs += before;
            seen.put(digitSum, before + 1);
        }
        return pairs > 0 ? pairs : -1;
    }

    private int addDigits(int number) {
        int total = 0;
        int rest = number;
        while (rest > 0) {
            total += rest % 10;
            rest /= 10;
        }
        return total;
    }
}
