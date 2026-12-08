class Solution {
    public List<List<Integer>> findMissingRanges(int[] nums, int lower, int upper) {
        List<List<Integer>> out = new ArrayList<>();
        long want = lower;
        for (int num : nums) {
            if (num > want) out.add(List.of((int) want, num - 1));
            want = (long) num + 1;
        }
        if (want <= upper) out.add(List.of((int) want, upper));
        return out;
    }
}
