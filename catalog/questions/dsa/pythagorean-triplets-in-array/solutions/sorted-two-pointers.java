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
            int i = 0, j = k - 1;
            while (i < j) {
                int a = vals[i], b = vals[j];
                long s = squares[i] + squares[j];
                if (s == c2) {
                    result.add(Arrays.asList(a, b, c));
                    i++;
                    j--;
                } else if (s < c2) {
                    i++;
                } else {
                    j--;
                }
            }
        }
        return result;
    }
}
