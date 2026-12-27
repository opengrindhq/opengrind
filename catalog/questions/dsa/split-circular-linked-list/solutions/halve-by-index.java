class Solution {
    public List<List<Integer>> splitCircular(int[] values) {
        int half = values.length / 2;
        List<Integer> first = new ArrayList<>();
        List<Integer> second = new ArrayList<>();
        for (int i = 0; i < values.length; i++) {
            int value = values[i];
            if (i < half) {
                first.add(value);
            } else {
                second.add(value);
            }
        }
        List<List<Integer>> result = new ArrayList<>();
        result.add(first);
        result.add(second);
        return result;
    }
}
