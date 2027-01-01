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
                int shifted = reversedX * 10; // make room for one more digit
                reversedX = shifted + digit;
                rest /= 10;
            }
            seen.add(reversedX);
        }
        return seen.size();
    }
}
