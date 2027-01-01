class Solution {
    public String alternatingCase(String s) {
        StringBuilder out = new StringBuilder();
        int count = 0;  // letters passed so far
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (Character.isLetter(ch)) {
                int turn = count % 2;  // 0: lowercase, 1: uppercase
                out.append(turn == 0 ? Character.toLowerCase(ch) : Character.toUpperCase(ch));
                count++;
            } else {
                out.append(ch);
            }
        }
        return out.toString();
    }
}
