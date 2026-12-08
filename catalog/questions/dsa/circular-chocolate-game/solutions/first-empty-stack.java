class Solution {
    public String chocolateWinner(int[] stacks) {
        int first = 0;
        for (int i = 1; i < stacks.length; i++) {
            if (stacks[i] < stacks[first]) first = i;
        }
        long turn = (long) stacks[first] * stacks.length + first;
        return turn % 2 == 1 ? "Alice" : "Bob";
    }
}
