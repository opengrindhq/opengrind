class Solution {
    public int smallestRangeI(int[] nums, int k) {
        int smallest = nums[0];
        int largest = nums[0];
        for (int value : nums) {
            smallest = Math.min(smallest, value);
            largest = Math.max(largest, value);
        }
        // The smallest value can rise by k at most, and the largest can drop by k at most.
        int raised = smallest + k;
        int lowered = largest - k;
        int gap = lowered - raised;
        // Below zero, the two have passed each other, so every value can become the same number.
        int answer = Math.max(0, gap);
        return answer;
    }
}
