class Solution {
    public List<Boolean> isArraySpecial(int[] nums, int[][] queries) {
        List<Boolean> answers = new ArrayList<>();
        for (int[] query : queries) {
            int left = query[0], right = query[1];
            boolean special = true;
            for (int i = left + 1; i <= right; i++) {
                int prev = nums[i - 1];
                int cur = nums[i];
                boolean sameParity = (cur - prev) % 2 == 0;
                if (sameParity) {
                    special = false;
                }
            }
            answers.add(special);
        }
        return answers;
    }
}
