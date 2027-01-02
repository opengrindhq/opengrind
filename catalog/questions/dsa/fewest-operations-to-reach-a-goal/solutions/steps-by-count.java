class Solution {
    public int minimumOperations(int[] nums, int start, int goal) {
        List<Integer> values = new ArrayList<>();
        values.add(start);
        // A shortest route starts a step from each value at most once, so 1001 rounds are enough.
        for (int count = 1; count <= 1001; count++) {
            List<Integer> landed = new ArrayList<>();
            Set<Integer> seenThisRound = new HashSet<>();
            for (int x : values) {
                for (int num : nums) {
                    int[] moves = {x + num, x - num, x ^ num};
                    for (int y : moves) {
                        if (y == goal) return count;
                        if (y >= 0 && y <= 1000 && !seenThisRound.contains(y)) {
                            seenThisRound.add(y);
                            landed.add(y);
                        }
                    }
                }
            }
            values = landed;
        }
        return -1;
    }
}
