class Solution {
    public int arithmeticTriplets(int[] nums, int diff) {
        Set<Integer> seen = new HashSet<>();
        for (int x : nums) {
            seen.add(x);
        }
        int count = 0;
        for (int x : nums) {
            int middle = x + diff;
            int third = x + 2 * diff;
            if (seen.contains(middle) && seen.contains(third)) {
                count++;
            }
        }
        return count;
    }
}
