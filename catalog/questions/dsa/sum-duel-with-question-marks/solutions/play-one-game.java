import java.util.ArrayList;
import java.util.List;

class Solution {
    public boolean sumGame(String num) {
        int half = num.length() / 2;
        char[] board = num.toCharArray();
        List<Integer> spots = new ArrayList<>();
        double first = 0, second = 0;
        for (int i = 0; i < num.length(); i++) {
            char ch = num.charAt(i);
            if (ch == '?') spots.add(i);
            // 4.5 is the middle of 0 to 9. Halves are exact in a double.
            double worth = ch == '?' ? 4.5 : ch - '0';
            if (i < half) {
                first += worth;
            } else {
                second += worth;
            }
        }
        if (spots.size() % 2 == 1) return true;

        double[] leads = new double[spots.size() + 1];
        leads[0] = first - second;
        for (int turn = 0; turn < spots.size(); turn++) {
            int spot = spots.get(turn);
            String player = turn % 2 == 0 ? "Alice" : "Bob";
            double lead = leads[turn];
            double shift;
            if (player.equals("Alice")) {
                shift = lead >= 0 ? 4.5 : -4.5;
            } else {
                shift = Math.max(-4.5, Math.min(4.5, -lead));
            }
            int digit = (int) (spot < half ? 4.5 + shift : 4.5 - shift);
            board[spot] = (char) ('0' + digit);
            double after = lead + shift;
            leads[turn + 1] = after;
        }
        return leads[spots.size()] != 0;
    }
}
