class Solution {
    public int[] distinctReport(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        for (int x : nums) {
            seen.add(x);
        }
        int[] result = new int[seen.size() + 1];
        result[0] = seen.size();
        int i = 1;
        for (int x : seen) {
            result[i++] = x;
        }
        Arrays.sort(result, 1, result.length);
        return result;
    }
}
