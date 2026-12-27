class Solution {
    public boolean isPrintable(int[][] targetGrid) {
        int rows = targetGrid.length, cols = targetGrid[0].length;
        int maxColour = 0;
        for (int[] row : targetGrid)
            for (int colour : row) maxColour = Math.max(maxColour, colour);

        // The smallest rectangle that holds every cell of each colour. bottom stays -1 for a colour not in the grid.
        int[] top = new int[maxColour + 1], bottom = new int[maxColour + 1];
        int[] left = new int[maxColour + 1], right = new int[maxColour + 1];
        Arrays.fill(top, rows);
        Arrays.fill(bottom, -1);
        Arrays.fill(left, cols);
        Arrays.fill(right, -1);
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                int colour = targetGrid[r][c];
                top[colour] = Math.min(top[colour], r);
                bottom[colour] = Math.max(bottom[colour], r);
                left[colour] = Math.min(left[colour], c);
                right[colour] = Math.max(right[colour], c);
            }
        }
        List<Integer> colours = new ArrayList<>();
        for (int colour = 0; colour <= maxColour; colour++)
            if (bottom[colour] >= 0) colours.add(colour);

        // {under, over}: over shows inside under's rectangle, so under is printed before over. Each fact once.
        List<int[]> arrows = new ArrayList<>();
        for (int under : colours) {
            boolean[] inside = new boolean[maxColour + 1];
            for (int r = top[under]; r <= bottom[under]; r++) {
                for (int c = left[under]; c <= right[under]; c++) {
                    int over = targetGrid[r][c];
                    if (over != under && !inside[over]) {
                        inside[over] = true;
                        arrows.add(new int[] {under, over});
                    }
                }
            }
        }

        List<List<Integer>> after = new ArrayList<>(); // the colours that wait for each one
        for (int colour = 0; colour <= maxColour; colour++) after.add(new ArrayList<>());
        int[] waitingOn = new int[maxColour + 1]; // how many colours each one still waits for
        for (int[] arrow : arrows) {
            int first = arrow[0], later = arrow[1];
            after.get(first).add(later);
            waitingOn[later]++;
        }

        // Print a colour that waits for nothing, then release the colours it held back.
        Deque<Integer> ready = new ArrayDeque<>();
        for (int colour : colours)
            if (waitingOn[colour] == 0) ready.push(colour);
        int printed = 0;
        while (!ready.isEmpty()) {
            int layer = ready.pop();
            printed++;
            for (int later : after.get(layer))
                if (--waitingOn[later] == 0) ready.push(later);
        }
        return printed == colours.size();
    }
}
