import java.util.Arrays;

class Solution {
    public boolean containsDuplicate(int[] nums) {
        int[] ordered = nums.clone(); // a sorted copy: equal values end up side by side
        Arrays.sort(ordered);
        for (int i = 1; i < ordered.length; i++) {
            int before = ordered[i - 1];
            int value = ordered[i];
            if (value == before) {
                return true;
            }
        }
        return false;
    }
}
