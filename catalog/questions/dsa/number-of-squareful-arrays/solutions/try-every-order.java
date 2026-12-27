class Solution {
    private int[] nums;
    private int[] order;
    private boolean[] placed;
    private long total;

    public int numSquarefulPerms(int[] nums) {
        this.nums = nums;
        order = new int[nums.length];
        placed = new boolean[nums.length];
        total = 0;
        place(0);
        long answer = total;
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            counts.merge(x, 1, Integer::sum);
        }
        for (int c : counts.values()) {
            for (int f = 2; f <= c; f++) {
                answer /= f;
            }
        }
        return (int) answer;
    }

    // The first `count` places of the order are filled. Try each number not placed yet in the next one.
    private void place(int count) {
        if (count == nums.length) {
            int[] row = new int[nums.length];
            for (int at = 0; at < nums.length; at++) row[at] = nums[order[at]];
            boolean squareful = isSquareful(row);
            if (squareful) total++;
            return;
        }
        for (int i = 0; i < nums.length; i++) {
            if (placed[i]) continue;
            placed[i] = true;
            order[count] = i;
            place(count + 1);
            placed[i] = false;
        }
    }

    private boolean isSquareful(int[] row) {
        for (int at = 0; at + 1 < row.length; at++) {
            long s = (long) row[at] + row[at + 1];
            long root = Math.round(Math.sqrt((double) s));
            if (root * root != s) return false;
        }
        return true;
    }
}
