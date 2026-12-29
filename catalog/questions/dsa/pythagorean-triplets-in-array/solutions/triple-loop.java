class Solution {
    public List<List<Integer>> findTriplets(int[] nums) {
        TreeSet<Integer> distinct = new TreeSet<>();
        for (int x : nums) distinct.add(x);
        int[] vals = new int[distinct.size()];
        long[] squares = new long[vals.length];
        int t = 0;
        for (int v : distinct) {
            vals[t] = v;
            squares[t] = (long) v * v;
            t++;
        }
        List<List<Integer>> result = new ArrayList<>();
        for (int k = 0; k < vals.length; k++) {
            int c = vals[k];
            long c2 = squares[k];
            for (int i = 0; i < k; i++) {
                for (int j = i + 1; j < k; j++) {
                    if (squares[i] + squares[j] == c2) {
                        result.add(Arrays.asList(vals[i], vals[j], c));
                    }
                }
            }
        }
        return result;
    }
}
