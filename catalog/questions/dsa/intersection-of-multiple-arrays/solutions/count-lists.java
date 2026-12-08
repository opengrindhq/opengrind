class Solution {
    public int[] intersection(int[][] nums) {
        int[] counts = new int[1001];
        for (int[] values : nums) {
            for (int v : values) {
                counts[v]++;
            }
        }
        // Values are distinct within a list, so a count equal to the number of lists means "in every list".
        List<Integer> found = new ArrayList<>();
        for (int v = 1; v <= 1000; v++) {
            if (counts[v] == nums.length) {
                found.add(v);
            }
        }
        int[] result = new int[found.size()];
        for (int i = 0; i < found.size(); i++) {
            result[i] = found.get(i);
        }
        return result;
    }
}
