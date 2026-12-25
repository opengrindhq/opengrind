class Solution {
    public List<List<Integer>> minimumAbsDifference(int[] arr) {
        int[] values = arr.clone();
        Arrays.sort(values);
        int best = values[1] - values[0];
        for (int i = 0; i < values.length - 1; i++) {
            int gap = values[i + 1] - values[i];
            best = Math.min(best, gap);
        }
        // A second walk, once the smallest gap is known.
        List<List<Integer>> pairs = new ArrayList<>();
        for (int i = 0; i < values.length - 1; i++) {
            int gap = values[i + 1] - values[i];
            if (gap == best) pairs.add(Arrays.asList(values[i], values[i + 1]));
        }
        return pairs;
    }
}
