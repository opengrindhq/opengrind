class Solution {
    public long maxScore(int[] nums, int x) {
        // best[j] is the highest score of a walk that ends at position j.
        long[] best = new long[nums.length];
        best[0] = nums[0];
        long answer = nums[0];
        for (int j = 1; j < nums.length; j++) {
            long before = -(1L << 60);
            for (int i = 0; i < j; i++) {
                // The score position i arrives with, after losing x if the parity changes.
                long arrive = best[i] - (nums[i] % 2 != nums[j] % 2 ? x : 0);
                before = Math.max(before, arrive);
            }
            long here = before + nums[j];
            best[j] = here;
            answer = Math.max(answer, here);
        }
        return answer;
    }
}
