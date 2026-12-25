class Solution {
    public int[] prisonAfterNDays(int[] cells, int n) {
        int[] state = cells.clone();
        for (int day = 0; day < n; day++) {
            // A separate row for the new day, so every cell reads yesterday's values.
            int[] nextState = new int[state.length];
            for (int i = 1; i + 1 < state.length; i++) {
                int left = state[i - 1];
                int right = state[i + 1];
                nextState[i] = left == right ? 1 : 0;
            }
            state = nextState;
        }
        return state;
    }
}
