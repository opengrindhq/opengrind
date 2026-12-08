class Solution {
    private static final int UNDECIDED = 0, MOUSE_WINS = 1, CAT_WINS = 2;

    public int catMouseGame(int[][] graph) {
        int n = graph.length;
        int[] result = new int[2 * n * n];
        int[] movesLeft = new int[2 * n * n];
        for (int mouse = 0; mouse < n; mouse++) {
            for (int cat = 1; cat < n; cat++) {
                movesLeft[stateIndex(n, mouse, cat, 0)] = graph[mouse].length;
                int catMoves = 0;
                for (int x : graph[cat]) {
                    if (x != 0) catMoves++;
                }
                movesLeft[stateIndex(n, mouse, cat, 1)] = catMoves;
            }
        }
        ArrayDeque<int[]> pending = new ArrayDeque<>();
        for (int cat = 1; cat < n; cat++) {
            for (int turn = 0; turn < 2; turn++) {
                result[stateIndex(n, 0, cat, turn)] = MOUSE_WINS;
                pending.add(new int[] {0, cat, turn});
            }
        }
        for (int mouse = 1; mouse < n; mouse++) {
            for (int turn = 0; turn < 2; turn++) {
                result[stateIndex(n, mouse, mouse, turn)] = CAT_WINS;
                pending.add(new int[] {mouse, mouse, turn});
            }
        }
        while (!pending.isEmpty()) {
            int[] state = pending.poll();
            int mouse = state[0], cat = state[1], turn = state[2];
            int outcome = result[stateIndex(n, mouse, cat, turn)];
            if (turn == 1) {
                for (int previous : graph[mouse]) {
                    int i = stateIndex(n, previous, cat, 0);
                    if (result[i] != UNDECIDED) continue;
                    if (outcome == MOUSE_WINS) {
                        result[i] = MOUSE_WINS;
                        pending.add(new int[] {previous, cat, 0});
                    } else if (--movesLeft[i] == 0) {
                        result[i] = CAT_WINS;
                        pending.add(new int[] {previous, cat, 0});
                    }
                }
            } else {
                for (int previous : graph[cat]) {
                    if (previous == 0) continue;
                    int i = stateIndex(n, mouse, previous, 1);
                    if (result[i] != UNDECIDED) continue;
                    if (outcome == CAT_WINS) {
                        result[i] = CAT_WINS;
                        pending.add(new int[] {mouse, previous, 1});
                    } else if (--movesLeft[i] == 0) {
                        result[i] = MOUSE_WINS;
                        pending.add(new int[] {mouse, previous, 1});
                    }
                }
            }
        }
        return result[stateIndex(n, 1, 2, 0)];
    }

    private static int stateIndex(int n, int mouse, int cat, int turn) {
        return (mouse * n + cat) * 2 + turn;
    }
}
