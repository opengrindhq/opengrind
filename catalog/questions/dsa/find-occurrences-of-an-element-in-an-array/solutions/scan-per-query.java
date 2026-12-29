class Solution {
    public int[] occurrencesOfElement(int[] nums, int[] queries, int x) {
        int[] answer = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            int q = queries[k];
            int seen = 0;
            int found = -1;
            for (int i = 0; i < nums.length; i++) {
                if (nums[i] == x) {
                    seen++;
                    if (seen == q) {
                        found = i;
                        break;
                    }
                }
            }
            answer[k] = found;
        }
        return answer;
    }
}
