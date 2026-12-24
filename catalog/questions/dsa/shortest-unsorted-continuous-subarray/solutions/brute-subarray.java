import java.util.Arrays;

class Solution {
    public int findUnsortedSubarray(int[] nums) {
        int n = nums.length;
        int[] target = nums.clone();
        Arrays.sort(target);
        if (Arrays.equals(nums, target)) return 0;
        int best = n;
        for (int i = 0; i < n; i++) {
            for (int j = i; j < n; j++) {
                if (j - i + 1 >= best) continue;
                int[] candidate = nums.clone();
                Arrays.sort(candidate, i, j + 1);
                if (Arrays.equals(candidate, target)) best = j - i + 1;
            }
        }
        return best;
    }
}
