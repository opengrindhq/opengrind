class Solution {
    public int numTimesAllBlue(int[] flips) {
        int highest = 0, count = 0;
        for (int step = 1; step <= flips.length; step++) {
            highest = Math.max(highest, flips[step - 1]);
            if (highest == step) count++;
        }
        return count;
    }
}
