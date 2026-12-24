class Solution {
    public List<List<Integer>> findMissingRanges(int[] nums, int lower, int upper) {
        Set<Integer> present = new HashSet<>();
        for (int num : nums) present.add(num);
        List<List<Integer>> out = new ArrayList<>();
        Integer start = null;
        for (int x = lower; x <= upper; x++) {
            if (present.contains(x)) {
                if (start != null) {
                    out.add(List.of(start, x - 1));
                    start = null;
                }
            } else if (start == null) {
                start = x;
            }
        }
        if (start != null) out.add(List.of(start, upper));
        return out;
    }
}
