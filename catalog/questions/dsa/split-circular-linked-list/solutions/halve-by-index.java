class Solution {
    public List<List<Integer>> splitCircular(int[] values) {
        int half = values.length / 2;
        List<Integer> first = new ArrayList<>();
        List<Integer> second = new ArrayList<>();
        for (int i = 0; i < values.length; i++) {
            if (i < half) {
                first.add(values[i]);
            } else {
                second.add(values[i]);
            }
        }
        List<List<Integer>> result = new ArrayList<>();
        result.add(first);
        result.add(second);
        return result;
    }
}
