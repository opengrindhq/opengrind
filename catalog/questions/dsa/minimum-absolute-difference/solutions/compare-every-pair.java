class Solution {
    public List<List<Integer>> minimumAbsDifference(int[] arr) {
        int n = arr.length;
        int best = Math.abs(arr[0] - arr[1]);
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int low = Math.min(arr[i], arr[j]);
                int high = Math.max(arr[i], arr[j]);
                int gap = high - low;
                best = Math.min(best, gap);
            }
        }
        List<List<Integer>> pairs = new ArrayList<>();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int low = Math.min(arr[i], arr[j]);
                int high = Math.max(arr[i], arr[j]);
                int gap = high - low;
                if (gap == best) pairs.add(Arrays.asList(low, high));
            }
        }
        // Two pairs that tie never share their smaller value, so comparing it is enough.
        pairs.sort((p, q) -> Integer.compare(p.get(0), q.get(0)));
        return pairs;
    }
}
