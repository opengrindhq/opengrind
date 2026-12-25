class Solution {
    public List<List<Integer>> minimumAbsDifference(int[] arr) {
        int[] values = arr.clone();
        Arrays.sort(values);
        int best = values[1] - values[0];
        for (int i = 0; i < values.length - 1; i++) {
            int low = values[i];
            int high = values[i + 1];
            int gap = high - low;
            best = Math.min(best, gap);
        }
        // A second walk, once the smallest gap is known.
        List<List<Integer>> pairs = new ArrayList<>();
        for (int i = 0; i < values.length - 1; i++) {
            int low = values[i];
            int high = values[i + 1];
            int gap = high - low;
            if (gap == best) pairs.add(Arrays.asList(low, high));
        }
        return pairs;
    }
}
