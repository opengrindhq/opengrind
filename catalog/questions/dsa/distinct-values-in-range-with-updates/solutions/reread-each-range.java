class Solution {
    public int[] distinctInRanges(int[] nums, int[][] ops) {
        int[] arr = new int[nums.length + 1]; // positions start at 1, so slot 0 is unused
        System.arraycopy(nums, 0, arr, 1, nums.length);
        List<Integer> answers = new ArrayList<>();
        for (int[] op : ops) {
            if (op[0] == 1) {
                int l = op[1], r = op[2];
                Set<Integer> seen = new HashSet<>();
                for (int position = l; position <= r; position++) seen.add(arr[position]);
                int distinct = seen.size();
                answers.add(distinct);
            } else {
                int p = op[1], newVal = op[2];
                arr[p] = newVal;
            }
        }
        return answers.stream().mapToInt(Integer::intValue).toArray();
    }
}
