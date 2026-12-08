class Solution {
    public int beautifulSubsets(int[] nums, int k) {
        TreeMap<Integer, Integer> copies = new TreeMap<>();
        for (int x : nums) copies.merge(x, 1, Integer::sum);
        TreeMap<Integer, List<Integer>> chains = new TreeMap<>();
        for (int value : copies.keySet()) {
            chains.computeIfAbsent(value % k, r -> new ArrayList<>()).add(value);
        }
        long answer = 1;
        for (List<Integer> values : chains.values()) {
            // Ways so far along this line: the last value is left out, or it is picked.
            long leftOut = 1, picked = 0;
            int previous = -1;  // every value is at least 1, so -1 means "none yet"
            for (int value : values) {
                long ways = (1L << copies.get(value)) - 1;
                long newPicked = (previous != -1 && previous + k == value)
                        ? leftOut * ways
                        : (leftOut + picked) * ways;
                leftOut = leftOut + picked;
                picked = newPicked;
                previous = value;
            }
            answer *= leftOut + picked;
        }
        return (int) (answer - 1);
    }
}
