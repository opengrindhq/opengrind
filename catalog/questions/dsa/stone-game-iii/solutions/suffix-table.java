class Solution {
    public String stoneGameIii(int[] values) {
        int n = values.length;
        // rest[i] is the total of the piles from i to the end.
        long[] rest = new long[n + 1];
        for (int i = n - 1; i >= 0; i--) rest[i] = rest[i + 1] + values[i];
        // lead[i] is how far ahead the player to move can finish from pile i onward.
        long[] lead = new long[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            long[] options = new long[Math.min(3, n - i)];  // how each choice, taking 1, 2 or 3 piles, would end
            for (int take = 1; take <= options.length; take++) {
                long gain = rest[i] - rest[i + take];
                options[take - 1] = gain - lead[i + take];
            }
            lead[i] = java.util.Arrays.stream(options).max().getAsLong();
        }
        if (lead[0] > 0) return "Alice";
        if (lead[0] < 0) return "Bob";
        return "Tie";
    }
}
