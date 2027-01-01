class Solution {
    public int minElement(int[] nums) {
        int[] newNums = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            String digits = Integer.toString(nums[i]);
            int total = 0;
            for (char ch : digits.toCharArray()) {
                total += ch - '0';
            }
            newNums[i] = total;
        }
        int best = newNums[0];
        for (int total : newNums) {
            best = Math.min(best, total);
        }
        return best;
    }
}
