class Solution {
    private static class Choice {
        int[][] path = new int[8][]; // the square the piece stands on at seconds 0 to 7
        int steps;                   // how many seconds it travels before it stops
    }

    private static List<int[]> linesOf(String piece) {
        List<int[]> lines = new ArrayList<>();
        if (piece.equals("rook") || piece.equals("queen")) {
            lines.addAll(List.of(new int[]{1, 0}, new int[]{-1, 0}, new int[]{0, 1}, new int[]{0, -1}));
        }
        if (piece.equals("bishop") || piece.equals("queen")) {
            lines.addAll(List.of(new int[]{1, 1}, new int[]{1, -1}, new int[]{-1, 1}, new int[]{-1, -1}));
        }
        return lines;
    }

    private static boolean onBoard(int r, int c) {
        return 1 <= r && r <= 8 && 1 <= c && c <= 8;
    }

    // Stay put, or travel along one of the piece's lines to a square on the board.
    private static List<Choice> choicesFor(String piece, int r, int c) {
        List<Choice> choices = new ArrayList<>();
        Choice stay = new Choice();
        for (int t = 0; t < 8; t++) {
            stay.path[t] = new int[]{r, c};
        }
        choices.add(stay);
        for (int[] line : linesOf(piece)) {
            int dr = line[0], dc = line[1];
            // How many squares this line has before the edge of the board.
            int reach = 0;
            while (onBoard(r + dr * (reach + 1), c + dc * (reach + 1))) {
                reach++;
            }
            for (int steps = 1; steps <= reach; steps++) {
                Choice choice = new Choice();
                for (int t = 0; t < 8; t++) {
                    int walked = Math.min(t, steps);
                    choice.path[t] = new int[]{r + dr * walked, c + dc * walked};
                }
                choice.steps = steps;
                choices.add(choice);
            }
        }
        return choices;
    }

    // The first second at which two pieces share a square, or 0 if they never do.
    private static int firstClash(Choice[] chosen) {
        // Nothing moves after the last arrival, so the check stops there.
        int lastArrival = 0;
        for (Choice choice : chosen) {
            lastArrival = Math.max(lastArrival, choice.steps);
        }
        for (int t = 1; t <= lastArrival; t++) {
            for (int i = 0; i < chosen.length; i++) {
                for (int j = i + 1; j < chosen.length; j++) {
                    int[] a = chosen[i].path[t], b = chosen[j].path[t];
                    if (a[0] == b[0] && a[1] == b[1]) {
                        return t;
                    }
                }
            }
        }
        return 0;
    }

    // Pieces before i have their choice. Counts the ways to finish that never clash.
    private static int countFrom(List<List<Choice>> options, Choice[] chosen, int i) {
        if (i == options.size()) {
            return firstClash(chosen) == 0 ? 1 : 0;
        }
        int count = 0;
        for (Choice choice : options.get(i)) {
            chosen[i] = choice;
            count += countFrom(options, chosen, i + 1);
        }
        return count;
    }

    public int countCombinations(String[] pieces, int[][] positions) {
        List<List<Choice>> options = new ArrayList<>();
        for (int i = 0; i < pieces.length; i++) {
            options.add(choicesFor(pieces[i], positions[i][0], positions[i][1]));
        }
        return countFrom(options, new Choice[pieces.length], 0);
    }
}
