class Solution {
    public List<String> diamond(int n) {
        List<String> lines = new ArrayList<>();
        int width = 2 * n - 1;
        for (int r = 0; r < width; r++) {
            int half = n - 1 - Math.abs(r - (n - 1));
            int length = 2 * half + 1;
            StringBuilder sb = new StringBuilder();
            for (int k = 0; k < n - 1 - half; k++) sb.append(' ');
            for (int j = 0; j < length; j++) sb.append((char) ('1' + j % 9));
            lines.add(sb.toString());
        }
        return lines;
    }
}
