class Solution {
    public int numTimesAllBlue(int[] flips) {
        int n = flips.length;
        int[] row = new int[n + 1];
        int count = 0;
        for (int step = 1; step <= n; step++) {
            int position = flips[step - 1];
            row[position] = 1;
            boolean linedUp = true;
            for (int bit = 1; bit <= step; bit++) {
                if (row[bit] == 0) {
                    linedUp = false;
                    break;
                }
            }
            if (linedUp) count++;
        }
        return count;
    }
}
