class Solution {
    public boolean increasingTriplet(int[] nums) {
        int n = nums.length;
        for (int j = 1; j < n - 1; j++) {
            boolean smallerBefore = false;
            for (int i = 0; i < j && !smallerBefore; i++) smallerBefore = nums[i] < nums[j];
            boolean largerAfter = false;
            for (int k = j + 1; k < n && !largerAfter; k++) largerAfter = nums[k] > nums[j];
            if (smallerBefore && largerAfter) return true;
        }
        return false;
    }
}
