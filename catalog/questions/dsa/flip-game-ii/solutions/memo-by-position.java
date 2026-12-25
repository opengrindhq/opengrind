import java.util.HashMap;
import java.util.Map;

class Solution {
    private Map<String, Boolean> memo;

    public boolean canWin(String currentState) {
        memo = new HashMap<>();
        return moverWins(currentState);
    }

    private boolean moverWins(String state) {
        if (memo.containsKey(state)) return memo.get(state);
        boolean result = false;
        for (int i = 0; i + 1 < state.length(); i++) {
            if (state.charAt(i) == '+' && state.charAt(i + 1) == '+') {
                String after = state.substring(0, i) + "--" + state.substring(i + 2);
                boolean otherWins = moverWins(after);
                if (!otherWins) {
                    result = true;
                    break;
                }
            }
        }
        memo.put(state, result);
        return result;
    }
}
