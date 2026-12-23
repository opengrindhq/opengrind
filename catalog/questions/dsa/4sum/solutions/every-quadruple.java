import java.util.*;

class Solution {
    public List<List<Integer>> fourSum(int[] nums, int target) {
        Set<List<Integer>> found = new HashSet<>();
        int n = nums.length;
        for (int i = 0; i < n - 3; i++) {
            for (int j = i + 1; j < n - 2; j++) {
                for (int k = j + 1; k < n - 1; k++) {
                    for (int m = k + 1; m < n; m++) {
                        long total = (long) nums[i] + nums[j] + nums[k] + nums[m];
                        if (total == target) {
                            List<Integer> group = Arrays.asList(nums[i], nums[j], nums[k], nums[m]);
                            Collections.sort(group);
                            found.add(group);  // sorted, so the same four values are kept once
                        }
                    }
                }
            }
        }
        return new ArrayList<>(found);
    }
}
