class Solution {
    private int[] nums;
    private int[] row;
    private boolean[] placed;
    private long total;

    public int numSquarefulPerms(int[] nums) {
        this.nums = nums;
        row = new int[nums.length];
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

    // The first `count` places of the row are filled. Try each number not placed yet in the next one.
    private void place(int count) {
        if (count == nums.length) {
            if (isSquareful()) total++;
            return;
        }
        for (int i = 0; i < nums.length; i++) {
            if (placed[i]) continue;
            placed[i] = true;
            row[count] = nums[i];
            place(count + 1);
            placed[i] = false;
        }
    }

    private boolean isSquareful() {
        for (int at = 0; at + 1 < row.length; at++) {
            long s = (long) row[at] + row[at + 1];
            long root = Math.round(Math.sqrt((double) s));
            if (root * root != s) return false;
        }
        return true;
    }
}
