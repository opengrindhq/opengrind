class Solution {
    public List<List<Integer>> findTriplets(int[] nums) {
        TreeSet<Integer> distinct = new TreeSet<>();
        for (int x : nums) distinct.add(x);
        int[] vals = new int[distinct.size()];
        int t = 0;
        for (int x : distinct) vals[t++] = x;
        List<List<Integer>> result = new ArrayList<>();
        for (int k = 0; k < vals.length; k++) {
            long c2 = (long) vals[k] * vals[k];
            int i = 0, j = k - 1;
            while (i < j) {
                long s = (long) vals[i] * vals[i] + (long) vals[j] * vals[j];
                if (s == c2) {
                    result.add(Arrays.asList(vals[i], vals[j], vals[k]));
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
