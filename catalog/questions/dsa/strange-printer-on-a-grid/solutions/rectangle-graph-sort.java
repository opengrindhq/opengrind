class Solution {
    public boolean isPrintable(int[][] targetGrid) {
        int maxColour = 0;
        for (int[] row : targetGrid)
            for (int colour : row) maxColour = Math.max(maxColour, colour);

        int[] top = new int[maxColour + 1], bottom = new int[maxColour + 1];
        int[] left = new int[maxColour + 1], right = new int[maxColour + 1];
        boolean[] present = new boolean[maxColour + 1];
        for (int r = 0; r < targetGrid.length; r++) {
            for (int c = 0; c < targetGrid[r].length; c++) {
                int colour = targetGrid[r][c];
                if (!present[colour]) {
                    present[colour] = true;
                    top[colour] = bottom[colour] = r;
                    left[colour] = right[colour] = c;
                } else {
                    top[colour] = Math.min(top[colour], r);
                    bottom[colour] = Math.max(bottom[colour], r);
                    left[colour] = Math.min(left[colour], c);
                    right[colour] = Math.max(right[colour], c);
                }
            }
        }

        boolean[][] mustFollow = new boolean[maxColour + 1][maxColour + 1];
        int[] waitingOn = new int[maxColour + 1];
        for (int colour = 0; colour <= maxColour; colour++) {
            if (!present[colour]) continue;
            for (int r = top[colour]; r <= bottom[colour]; r++)
                for (int c = left[colour]; c <= right[colour]; c++) {
                    int other = targetGrid[r][c];
                    if (other != colour && !mustFollow[colour][other]) {
                        mustFollow[colour][other] = true;
                        waitingOn[other]++;
                    }
                }
        }

        Deque<Integer> ready = new ArrayDeque<>();
        int total = 0;
        for (int colour = 0; colour <= maxColour; colour++) {
            if (!present[colour]) continue;
            total++;
            if (waitingOn[colour] == 0) ready.push(colour);
        }
        int printed = 0;
        while (!ready.isEmpty()) {
            int colour = ready.pop();
            printed++;
            for (int other = 0; other <= maxColour; other++)
                if (mustFollow[colour][other] && --waitingOn[other] == 0) ready.push(other);
        }
        return printed == total;
    }
}
