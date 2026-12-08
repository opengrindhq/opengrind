class Solution {
    public String alphabetBoardPath(String target) {
        StringBuilder out = new StringBuilder();
        int r = 0, c = 0;
        for (char ch : target.toCharArray()) {
            int i = ch - 'a';
            int tr = i / 5, tc = i % 5;
            String vert = repeat(tr > r ? 'D' : 'U', Math.abs(tr - r));
            String horiz = repeat(tc > c ? 'R' : 'L', Math.abs(tc - c));
            // z is alone in the sixth row under the first column, so reach its column before going down.
            out.append(tr == 5 ? horiz + vert : vert + horiz);
            out.append('!');
            r = tr;
            c = tc;
        }
        return out.toString();
    }

    private String repeat(char ch, int times) {
        StringBuilder sb = new StringBuilder();
        for (int j = 0; j < times; j++) sb.append(ch);
        return sb.toString();
    }
}
