class Solution {
    public int minimumOperations(int[] nums) {
        int ones = 0, twos = 0, threes = 0;  // the longest kept run that ends in a 1, a 2 and a 3
        for (int x : nums) {
            if (x == 1) {
                ones++;
            } else if (x == 2) {
                twos = Math.max(ones, twos) + 1;
            } else {
                threes = Math.max(Math.max(ones, twos), threes) + 1;
            }
        }
        return nums.length - Math.max(Math.max(ones, twos), threes);
    }
}
