class Solution {
    public int[] lastVisitedIntegers(int[] nums) {
        List<Integer> ans = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] != -1) {
                continue;
            }
            int start = i;  // where this run of -1s begins
            while (start > 0 && nums[start - 1] == -1) {
                start--;
            }
            int k = i - start + 1;

            int found = 0;  // positives met on the way back
            int j = start;
            while (j > 0 && found < k) {
                j--;
                if (nums[j] != -1) {
                    found++;
                }
            }
            int answer = found == k ? nums[j] : -1;
            ans.add(answer);
        }
        int[] out = new int[ans.size()];
        for (int i = 0; i < out.length; i++) {
            out[i] = ans.get(i);
        }
        return out;
    }
}
