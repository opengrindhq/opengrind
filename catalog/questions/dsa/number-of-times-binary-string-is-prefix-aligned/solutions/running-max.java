class Solution {
    public int numTimesAllBlue(int[] flips) {
        int highest = 0, count = 0;
        for (int step = 1; step <= flips.length; step++) {
            int position = flips[step - 1];
            highest = Math.max(highest, position);
            // The first `step` bits are all on exactly when the largest position is `step`.
            if (highest == step) count++;
        }
        return count;
    }
}
