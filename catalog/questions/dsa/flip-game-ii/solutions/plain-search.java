class Solution {
    public boolean canWin(String currentState) {
        return moverWins(currentState);
    }

    private boolean moverWins(String state) {
        for (int i = 0; i + 1 < state.length(); i++) {
            if (state.charAt(i) == '+' && state.charAt(i + 1) == '+') {
                String after = state.substring(0, i) + "--" + state.substring(i + 2);
                boolean otherWins = moverWins(after);
                if (!otherWins) return true;
            }
        }
        return false;
    }
}
