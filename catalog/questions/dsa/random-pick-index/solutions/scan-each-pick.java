class Solution {
    private final int[] nums;
    private final Random random = new Random();

    public Solution(int[] nums) {
        this.nums = nums;
    }

    public int pick(int target) {
        int answer = -1;
        int seen = 0;
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            if (value == target) {
                seen++;
                // The newest match takes the answer with chance one over the number of matches seen so far.
                int draw = 1 + random.nextInt(seen);
                if (draw == 1) answer = i;
            }
        }
        return answer;
    }
}
