import java.util.Arrays;

class Solution {
    public boolean divideArray(int[] nums) {
        int[] ordered = nums.clone(); // a sorted copy: equal values end up side by side
        Arrays.sort(ordered);
        for (int i = 0; i < ordered.length; i += 2) {
            int first = ordered[i];
            int second = ordered[i + 1];
            if (first != second) {
                return false; // no copy of first is left to be its partner
            }
        }
        return true;
    }
}
