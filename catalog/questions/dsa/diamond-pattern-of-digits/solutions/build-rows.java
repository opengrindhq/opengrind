class Solution {
    public List<String> diamond(int n) {
        int width = 2 * n - 1;
        int middle = n - 1;
        List<String> lines = new ArrayList<>();
        for (int r = 0; r < width; r++) {
            int pad = Math.abs(r - middle);
            int half = middle - pad;
            int length = half + 1 + half;
            StringBuilder line = new StringBuilder();
            for (int k = 0; k < pad; k++) line.append(' ');
            for (int p = 0; p < length; p++) line.append((char) ('1' + p % 9));
            lines.add(line.toString());
        }
        return lines;
    }
}
