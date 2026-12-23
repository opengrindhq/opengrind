import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public int[] getSubarrayBeauty(int[] nums, int k, int x) {
        int[] beauties = new int[nums.length - k + 1];
        for (int start = 0; start < beauties.length; start++) {
            List<Integer> negatives = new ArrayList<>();
            for (int i = start; i < start + k; i++) {
                if (nums[i] < 0) negatives.add(nums[i]);
            }
            Collections.sort(negatives);
            int count = negatives.size();
            int beauty = count >= x ? negatives.get(x - 1) : 0;
            beauties[start] = beauty;
        }
        return beauties;
    }
}
