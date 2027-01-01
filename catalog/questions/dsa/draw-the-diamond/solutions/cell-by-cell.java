class Solution {
    public List<String> drawDiamonds(int[][] cases) {
        List<String> out = new ArrayList<>();
        for (int[] cs : cases) {
            int r = cs[0], c = cs[1], s = cs[2];
            int edge = s - 1;
            for (int row = 0; row < r; row++) {
                for (int i = 0; i < 2 * s; i++) {
                    int dy = i < s ? s - 1 - i : i - s;
                    StringBuilder line = new StringBuilder();
                    for (int cell = 0; cell < c; cell++) {
                        for (int j = 0; j < 2 * s; j++) {
                            int dx = j < s ? s - 1 - j : j - s;
                            int d = dy + dx;
                            if (d < edge) line.append('o');
                            else if (d > edge) line.append('e');
                            else if ((i < s) == (j < s)) line.append('/');
                            else line.append('\\');
                        }
                    }
                    out.add(line.toString());
                }
            }
        }
        return out;
    }
}
