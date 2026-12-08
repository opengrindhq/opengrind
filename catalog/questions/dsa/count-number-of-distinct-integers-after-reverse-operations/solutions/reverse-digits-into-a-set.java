class Solution {
    public int countDistinctIntegers(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        for (int x : nums) {
            seen.add(x);
            int reversed = 0;
            for (int v = x; v > 0; v /= 10) reversed = reversed * 10 + v % 10;
            seen.add(reversed);
        }
        return seen.size();
    }
}
