class Solution {
    public List<String> summaryRanges(int[] nums) {
        List<String> out = new ArrayList<>();
        int start = 0;
        for (int i = 0; i < nums.length; i++) {
            int first = nums[start], last = nums[i];
            // 64 bits, because one more than the largest int does not fit in an int.
            long wanted = (long) last + 1;
            if (i + 1 == nums.length || nums[i + 1] != wanted) {
                out.add(first == last ? String.valueOf(first) : first + "->" + last);
                start = i + 1;
            }
        }
        return out;
    }
}
