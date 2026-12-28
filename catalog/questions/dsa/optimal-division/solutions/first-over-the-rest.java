class Solution {
    public String optimalDivision(int[] nums) {
        StringBuilder result = new StringBuilder();
        result.append(nums[0]);
        if (nums.length == 1) return result.toString();
        if (nums.length == 2) return result.append('/').append(nums[1]).toString();
        // Every number after the first goes inside one bracket.
        result.append("/(");
        for (int i = 1; i < nums.length; i++) {
            int num = nums[i];
            if (i > 1) result.append('/');
            result.append(num);
        }
        result.append(')');
        return result.toString();
    }
}
