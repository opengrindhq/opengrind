class Solution {
    public String alternatingCase(String s) {
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            int before = 0;  // letters before position i, counted again each time
            for (int j = 0; j < i; j++) {
                if (Character.isLetter(s.charAt(j))) before++;
            }
            if (Character.isLetter(ch)) {
                int turn = before % 2;  // 0: lowercase, 1: uppercase
                out.append(turn == 0 ? Character.toLowerCase(ch) : Character.toUpperCase(ch));
            } else {
                out.append(ch);
            }
        }
        return out.toString();
    }
}
