class Solution {
    public int maxScore(int[] nums) {
        return best(nums, 1);
    }

    // The most the numbers still left can earn, when the next turn is `turn`.
    private int best(int[] remaining, int turn) {
        int size = remaining.length;
        int top = 0;
        for (int i = 0; i < size; i++) {
            for (int j = i + 1; j < size; j++) {
                int x = remaining[i], y = remaining[j];
                int[] rest = new int[size - 2];
                int filled = 0;
                for (int k = 0; k < size; k++) {
                    if (k != i && k != j) rest[filled++] = remaining[k];
                }
                int common = gcd(x, y);
                int gain = turn * common;
                int later = best(rest, turn + 1);  // what the turns after this one earn
                int score = gain + later;
                top = Math.max(top, score);
            }
        }
        return top;
    }

    private int gcd(int a, int b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
