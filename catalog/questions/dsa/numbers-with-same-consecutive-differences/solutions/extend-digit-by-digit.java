class Solution {
    public List<Integer> numsSameConsecDiff(int n, int k) {
        List<Integer> level = new ArrayList<>();
        for (int d = 1; d <= 9; d++) level.add(d);
        for (int len = 1; len < n; len++) {
            List<Integer> grown = new ArrayList<>();
            for (int value : level) {
                int last = value % 10;
                int up = last + k;
                int down = last - k;
                // A set keeps k = 0 from adding the same digit twice.
                Set<Integer> digits = new HashSet<>(Arrays.asList(up, down));
                for (int digit : digits) {
                    if (digit >= 0 && digit <= 9) grown.add(value * 10 + digit);
                }
            }
            level = grown;
        }
        return level;
    }
}
