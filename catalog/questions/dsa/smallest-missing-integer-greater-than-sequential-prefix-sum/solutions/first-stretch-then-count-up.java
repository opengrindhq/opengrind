class Solution {
    public int missingInteger(int[] nums) {
        int total = nums[0];
        for (int i = 1; i < nums.length; i++) {
            if (nums[i] != nums[i - 1] + 1) {
                break;
            }
            total += nums[i];
        }
        Set<Integer> present = new HashSet<>();
        for (int v : nums) {
            present.add(v);
        }
        int x = total;
        while (present.contains(x)) {
            x++;
        }
        return x;
    }
}
