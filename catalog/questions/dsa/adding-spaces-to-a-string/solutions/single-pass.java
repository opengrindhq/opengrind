class Solution {
    public String addSpaces(String s, int[] spaces) {
        StringBuilder out = new StringBuilder();
        int p = 0;
        for (int i = 0; i < s.length(); i++) {
            if (p < spaces.length && spaces[p] == i) {
                out.append(' ');
                p++;
            }
            out.append(s.charAt(i));
        }
        return out.toString();
    }
}
