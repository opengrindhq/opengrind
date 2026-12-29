class Solution {
    public int[] minDifference(int[] nums, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int qi = 0; qi < queries.length; qi++) {
            int l = queries[qi][0], r = queries[qi][1];
            TreeSet<Integer> distinct = new TreeSet<>();
            for (int at = l; at <= r; at++) distinct.add(nums[at]);
            List<Integer> values = new ArrayList<>(distinct); // each different value once, in order
            int best = -1;
            for (int i = 0; i + 1 < values.size(); i++) {
                int low = values.get(i), high = values.get(i + 1);
                int gap = high - low;
                if (best == -1 || gap < best) best = gap;
            }
            answers[qi] = best;
        }
        return answers;
    }
}
