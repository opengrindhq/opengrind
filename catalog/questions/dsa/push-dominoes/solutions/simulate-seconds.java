import java.util.Arrays;

class Solution {
    public String pushDominoes(String dominoes) {
        char[] state = dominoes.toCharArray();
        int n = state.length;
        while (true) {
            // Every fall in this second is judged by the line as it stood at the start of it.
            char[] after = state.clone();
            for (int i = 0; i < n; i++) {
                if (state[i] != '.') continue;
                boolean fromLeft = i > 0 && state[i - 1] == 'R';
                boolean fromRight = i < n - 1 && state[i + 1] == 'L';
                if (fromLeft && !fromRight) after[i] = 'R';
                else if (fromRight && !fromLeft) after[i] = 'L';
            }
            if (Arrays.equals(after, state)) return new String(state);
            state = after;
        }
    }
}
