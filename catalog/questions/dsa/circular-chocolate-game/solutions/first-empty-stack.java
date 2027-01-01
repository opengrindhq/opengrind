class Solution {
    public String chocolateWinner(int[] stacks) {
        int first = 0;
        int fewest = stacks[0];
        for (int i = 1; i < stacks.length; i++) {
            if (stacks[i] < fewest) {
                first = i;
                fewest = stacks[i];
            }
        }
        long lapTurns = (long) fewest * stacks.length;
        long turn = lapTurns + first;
        String winner = turn % 2 == 1 ? "Alice" : "Bob";
        return winner;
    }
}
