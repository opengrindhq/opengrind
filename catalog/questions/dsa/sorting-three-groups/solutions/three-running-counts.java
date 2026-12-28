class Solution {
    public int minimumOperations(int[] nums) {
        int ones = 0, twos = 0, threes = 0;  // the longest kept list that ends in a 1, a 2 and a 3
        for (int x : nums) {
            if (x == 1) {
                int before = ones;  // the longest list this number may follow
                ones = before + 1;
            } else if (x == 2) {
                int before = Math.max(ones, twos);
                twos = before + 1;
            } else {
                int before = Math.max(Math.max(ones, twos), threes);
                threes = before + 1;
            }
        }
        return nums.length - Math.max(Math.max(ones, twos), threes);
    }
}
