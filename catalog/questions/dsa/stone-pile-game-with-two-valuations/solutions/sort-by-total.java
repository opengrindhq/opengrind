class Solution {
    public int stonePileResult(int[] aliceValues, int[] bobValues) {
        int n = aliceValues.length;
        int[] swings = new int[n];
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            int up = aliceValues[i]; // how the lead moves if Alice takes stone i
            int down = -bobValues[i]; // and how it moves if Bob does
            int swing = up - down;
            swings[i] = swing;
            order[i] = i;
        }

        Arrays.sort(order, (x, y) -> Integer.compare(swings[y], swings[x]));
        long lead = 0; // Alice's points minus Bob's
        for (int turn = 0; turn < n; turn++) {
            int stone = order[turn];
            if (turn % 2 == 0) {
                lead += aliceValues[stone];
            } else {
                lead -= bobValues[stone];
            }
        }
        return Long.signum(lead);
    }
}
