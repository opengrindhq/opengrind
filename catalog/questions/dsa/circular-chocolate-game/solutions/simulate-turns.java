class Solution {
    public String chocolateWinner(int[] stacks) {
        int[] left = stacks.clone();
        int pointer = 0;
        long turn = 0;
        while (true) {
            String player = turn % 2 == 0 ? "Alice" : "Bob";
            if (left[pointer] == 0) return player.equals("Alice") ? "Bob" : "Alice";
            left[pointer]--;
            turn++;
            pointer = (pointer + 1) % left.length;
        }
    }
}
