class Solution {
    private static final int UNDECIDED = 0, MOUSE_WINS = 1, CAT_WINS = 2;

    public int catMouseGame(int[][] graph) {
        int n = graph.length;
        // A position is turn, mouse, cat. Turn 0: the mouse moves next; turn 1: the cat moves next.
        int[][][] result = new int[2][n][n];
        ArrayDeque<int[]> pending = new ArrayDeque<>();
        // The chase is over once the mouse is in the hole or both share a node, whoever moves next.
        for (int mouse = 0; mouse < n; mouse++) {
            for (int cat = 1; cat < n; cat++) {
                if (mouse != 0 && mouse != cat) continue;
                for (int turn = 0; turn < 2; turn++) {
                    result[turn][mouse][cat] = mouse == 0 ? MOUSE_WINS : CAT_WINS;
                    pending.add(new int[] {mouse, cat, turn});
                }
            }
        }
        // The cat may never enter the hole, so that neighbor is not one of its moves.
        List<List<Integer>> catMoves = new ArrayList<>();
        for (int[] neighbors : graph) {
            List<Integer> moves = new ArrayList<>();
            for (int node : neighbors) {
                if (node != 0) moves.add(node);
            }
            catMoves.add(moves);
        }
        int[][][] movesLeft = new int[2][n][n];
        for (int mouse = 0; mouse < n; mouse++) {
            for (int cat = 0; cat < n; cat++) {
                movesLeft[0][mouse][cat] = graph[mouse].length;
                movesLeft[1][mouse][cat] = catMoves.get(cat).size();
            }
        }
        while (!pending.isEmpty()) {
            int[] position = pending.poll();
            int mouse = position[0], cat = position[1], turn = position[2];
            int outcome = result[turn][mouse][cat];
            if (turn == 1) {
                // The mouse moved into `mouse` from `previous`, so that earlier position had the mouse to move.
                for (int previous : graph[mouse]) {
                    if (result[0][previous][cat] != UNDECIDED) continue;
                    movesLeft[0][previous][cat]--;
                    if (outcome == MOUSE_WINS || movesLeft[0][previous][cat] == 0) {
                        result[0][previous][cat] = outcome;
                        pending.add(new int[] {previous, cat, 0});
                    }
                }
            } else {
                // The cat moved into `cat` from `previous`, so that earlier position had the cat to move.
                for (int previous : catMoves.get(cat)) {
                    if (result[1][mouse][previous] != UNDECIDED) continue;
                    movesLeft[1][mouse][previous]--;
                    if (outcome == CAT_WINS || movesLeft[1][mouse][previous] == 0) {
                        result[1][mouse][previous] = outcome;
                        pending.add(new int[] {mouse, previous, 1});
                    }
                }
            }
        }
        return result[0][1][2];
    }
}
