class Solution {
    // One destination for one piece: where it stands at each second 0 to 7, and how many steps it takes.
    private static class Choice {
        int[] row = new int[8];
        int[] col = new int[8];
        int steps;
    }

    private static List<Choice> choicesFor(String piece, int r, int c) {
        List<int[]> lines = new ArrayList<>();
        if (piece.equals("rook") || piece.equals("queen")) {
            lines.add(new int[]{1, 0});
            lines.add(new int[]{-1, 0});
            lines.add(new int[]{0, 1});
            lines.add(new int[]{0, -1});
        }
        if (piece.equals("bishop") || piece.equals("queen")) {
            lines.add(new int[]{1, 1});
            lines.add(new int[]{1, -1});
            lines.add(new int[]{-1, 1});
            lines.add(new int[]{-1, -1});
        }
        List<Choice> out = new ArrayList<>();
        Choice stay = new Choice();
        for (int t = 0; t < 8; t++) {
            stay.row[t] = r;
            stay.col[t] = c;
        }
        stay.steps = 0;
        out.add(stay);
        for (int[] line : lines) {
            for (int steps = 1; steps <= 7; steps++) {
                int nr = r + line[0] * steps, nc = c + line[1] * steps;
                if (nr < 1 || nr > 8 || nc < 1 || nc > 8) {
                    break;
                }
                Choice ch = new Choice();
                for (int t = 0; t < 8; t++) {
                    int k = Math.min(t, steps);
                    ch.row[t] = r + line[0] * k;
                    ch.col[t] = c + line[1] * k;
                }
                ch.steps = steps;
                out.add(ch);
            }
        }
        return out;
    }

    private static boolean valid(Choice[] chosen) {
        int horizon = 0;
        for (Choice ch : chosen) {
            horizon = Math.max(horizon, ch.steps);
        }
        // Every second up to the last arrival, the pieces must stand on different squares.
        for (int t = 1; t <= horizon; t++) {
            for (int i = 0; i < chosen.length; i++) {
                for (int j = i + 1; j < chosen.length; j++) {
                    if (chosen[i].row[t] == chosen[j].row[t] && chosen[i].col[t] == chosen[j].col[t]) {
                        return false;
                    }
                }
            }
        }
        return true;
    }

    private static int countFrom(List<List<Choice>> options, Choice[] chosen, int i) {
        if (i == options.size()) {
            return valid(chosen) ? 1 : 0;
        }
        int total = 0;
        for (Choice ch : options.get(i)) {
            chosen[i] = ch;
            total += countFrom(options, chosen, i + 1);
        }
        return total;
    }

    public int countCombinations(String[] pieces, int[][] positions) {
        List<List<Choice>> options = new ArrayList<>();
        for (int i = 0; i < pieces.length; i++) {
            options.add(choicesFor(pieces[i], positions[i][0], positions[i][1]));
        }
        return countFrom(options, new Choice[pieces.length], 0);
    }
}
