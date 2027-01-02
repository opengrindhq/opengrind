class Solution {
    public List<String> drawDiamonds(int[][] cases) {
        List<String> out = new ArrayList<>();
        for (int[] cs : cases) {
            int r = cs[0], c = cs[1], s = cs[2];
            char[][] page = new char[r * 2 * s][c * 2 * s];
            for (char[] line : page) Arrays.fill(line, 'e');
            for (int row = 0; row < r; row++) {
                for (int cell = 0; cell < c; cell++) {
                    int top = row * 2 * s;
                    int left = cell * 2 * s;
                    for (int k = 0; k < s; k++) {
                        int upper = top + k;
                        int upperLeft = left + s - 1 - k;
                        int upperRight = left + s + k;
                        page[upper][upperLeft] = '/';
                        page[upper][upperRight] = '\\';
                        for (int x = upperLeft + 1; x < upperRight; x++) page[upper][x] = 'o';
                        int lower = top + s + k;
                        int lowerLeft = left + k;
                        int lowerRight = left + 2 * s - 1 - k;
                        page[lower][lowerLeft] = '\\';
                        page[lower][lowerRight] = '/';
                        for (int x = lowerLeft + 1; x < lowerRight; x++) page[lower][x] = 'o';
                    }
                }
            }
            for (char[] line : page) out.add(new String(line));
        }
        return out;
    }
}
