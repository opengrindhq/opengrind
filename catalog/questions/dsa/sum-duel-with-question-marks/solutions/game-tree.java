import java.util.HashMap;
import java.util.Map;

class Solution {
    private int half;
    private int total;
    private Map<String, Boolean> solved;

    public boolean sumGame(String num) {
        half = num.length() / 2;
        total = countMarks(num);
        solved = new HashMap<>();
        return aliceWins(num);
    }

    private int countMarks(String state) {
        int marks = 0;
        for (int i = 0; i < state.length(); i++) {
            if (state.charAt(i) == '?') marks++;
        }
        return marks;
    }

    private boolean sumsDiffer(String state) {
        int gap = 0;
        for (int i = 0; i < state.length(); i++) {
            int digit = state.charAt(i) - '0';
            gap += i < half ? digit : -digit;
        }
        return gap != 0;
    }

    private boolean aliceWins(String state) {
        int marks = countMarks(state);
        if (marks == 0) return sumsDiffer(state);
        if (solved.containsKey(state)) return solved.get(state);
        boolean aliceTurn = (total - marks) % 2 == 0;
        boolean best = !aliceTurn;
        for (int spot = 0; spot < state.length() && best != aliceTurn; spot++) {
            if (state.charAt(spot) != '?') continue;
            for (int digit = 0; digit < 10; digit++) {
                String after = state.substring(0, spot) + digit + state.substring(spot + 1);
                boolean wins = aliceWins(after);
                if (wins == aliceTurn) {
                    best = wins;
                    break;
                }
            }
        }
        solved.put(state, best);
        return best;
    }
}
