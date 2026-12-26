class Solution {
    public int isWinner(int[] player1, int[] player2) {
        int a = score(player1);
        int b = score(player2);
        if (a > b) {
            return 1;
        }
        if (b > a) {
            return 2;
        }
        return 0;
    }

    private int score(int[] pins) {
        int total = 0;
        for (int i = 0; i < pins.length; i++) {
            int x = pins[i];
            boolean strikeRecent = (i >= 1 && pins[i - 1] == 10) || (i >= 2 && pins[i - 2] == 10);
            int turnScore = strikeRecent ? 2 * x : x;
            total += turnScore;
        }
        return total;
    }
}
