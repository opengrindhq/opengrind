class Solution {
    public String optimalDivision(int[] nums) {
        StringBuilder out = new StringBuilder();
        out.append(nums[0]);
        if (nums.length == 1) return out.toString();
        if (nums.length == 2) return out.append('/').append(nums[1]).toString();
        out.append("/(");
        for (int i = 1; i < nums.length; i++) {
            if (i > 1) out.append('/');
            out.append(nums[i]);
        }
        return out.append(')').toString();
    }
}
