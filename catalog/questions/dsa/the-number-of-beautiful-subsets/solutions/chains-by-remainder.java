class Solution {
    public int beautifulSubsets(int[] nums, int k) {
        TreeMap<Integer, Integer> copies = new TreeMap<>();
        for (int x : nums) copies.merge(x, 1, Integer::sum);
        // Values exactly k apart share a remainder, so each remainder gets its own line, smallest value first.
        TreeMap<Integer, List<Integer>> chains = new TreeMap<>();
        for (int number : copies.keySet()) {
            int remainder = number % k;
            chains.computeIfAbsent(remainder, r -> new ArrayList<>()).add(number);
        }
        long answer = 1;
        for (List<Integer> values : chains.values()) {
            // Groups so far along this line: those without the last value, and those with it.
            long leftOut = 1, picked = 0;
            int previous = -1;  // every value is at least 1, so -1 means "none yet"
            for (int value : values) {
                // Any non-empty set of this value's positions can be picked.
                long ways = (1L << copies.get(value)) - 1;
                long soFar = leftOut + picked;
                boolean clash = previous != -1 && previous + k == value;
                long allowed = clash ? leftOut : soFar;
                leftOut = soFar;
                picked = allowed * ways;
                previous = value;
            }
            long lineTotal = leftOut + picked;
            answer *= lineTotal;
        }
        return (int) (answer - 1);
    }
}
