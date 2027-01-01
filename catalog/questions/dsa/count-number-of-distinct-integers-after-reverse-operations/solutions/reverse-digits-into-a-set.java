class Solution {
    public int countDistinctIntegers(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        for (int x : nums) {
            seen.add(x);
            // Take digits off the end of x and build the reverse as a number, so leading zeros never appear.
            int rest = x;
            int reversedX = 0;
            while (rest > 0) {
                int digit = rest % 10;
                reversedX = reversedX * 10 + digit;
                rest /= 10;
            }
            seen.add(reversedX);
        }
        return seen.size();
    }
}
