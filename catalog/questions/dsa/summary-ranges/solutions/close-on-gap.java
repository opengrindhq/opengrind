class Solution {
    public List<String> summaryRanges(int[] nums) {
        List<String> out = new ArrayList<>();
        int start = 0;
        for (int i = 0; i < nums.length; i++) {
            // Compare in 64 bits, so a gap across the whole int range cannot wrap.
            if (i + 1 == nums.length || (long) nums[i + 1] != (long) nums[i] + 1) {
                int first = nums[start], last = nums[i];
                out.add(first == last ? String.valueOf(first) : first + "->" + last);
                start = i + 1;
            }
        }
        return out;
    }
}
