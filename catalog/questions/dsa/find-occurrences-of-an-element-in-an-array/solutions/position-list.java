class Solution {
    public int[] occurrencesOfElement(int[] nums, int[] queries, int x) {
        int[] positions = new int[nums.length];
        int count = 0;
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] == x) {
                positions[count++] = i;
            }
        }
        int[] answer = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            int q = queries[k];
            int entry = q - 1;
            int found = q <= count ? positions[entry] : -1;
            answer[k] = found;
        }
        return answer;
    }
}
