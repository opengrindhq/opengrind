class Solution {
    public String addSpaces(String s, int[] spaces) {
        StringBuilder result = new StringBuilder();
        int p = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (p < spaces.length && spaces[p] == i) {
                result.append(' ');
                p++;
            }
            result.append(ch);
        }
        return result.toString();
    }
}
