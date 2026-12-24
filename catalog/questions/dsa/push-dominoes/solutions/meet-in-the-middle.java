class Solution {
    public String pushDominoes(String dominoes) {
        // An added push at each end, facing out, so every stretch has two ends and nothing extra falls.
        char[] cells = ("L" + dominoes + "R").toCharArray();
        int last = 0;  // position of the last push seen, the added one included
        for (int i = 1; i < cells.length; i++) {
            if (cells[i] == '.') continue;
            char left = cells[last], right = cells[i];
            int gap = i - last - 1;
            if (left == right) {
                for (int k = last + 1; k < i; k++) cells[k] = left;
            } else if (left == 'R' && right == 'L') {
                // The two waves meet in the middle; an odd middle domino stays standing.
                int half = gap / 2;
                for (int k = 0; k < half; k++) {
                    cells[last + 1 + k] = 'R';
                    cells[i - 1 - k] = 'L';
                }
            }
            last = i;
        }
        return new String(cells, 1, cells.length - 2);
    }
}
