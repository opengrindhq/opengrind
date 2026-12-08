class Solution {
    public List<List<Integer>> minimumAbsDifference(int[] arr) {
        int[] values = arr.clone();
        Arrays.sort(values);
        int best = Integer.MAX_VALUE;
        for (int i = 0; i + 1 < values.length; i++) {
            best = Math.min(best, values[i + 1] - values[i]);
        }
        List<List<Integer>> result = new ArrayList<>();
        for (int i = 0; i + 1 < values.length; i++) {
            if (values[i + 1] - values[i] == best) result.add(Arrays.asList(values[i], values[i + 1]));
        }
        return result;
    }
}
