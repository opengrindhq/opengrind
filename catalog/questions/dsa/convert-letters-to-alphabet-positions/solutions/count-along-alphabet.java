class Solution {
    public String convertLetters(String s) {
        char[] alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".toCharArray();
        StringBuilder parts = new StringBuilder();
        for (char ch : s.toCharArray()) {
            String piece;
            if (Character.isDigit(ch)) {
                piece = String.valueOf(ch);
            } else {
                char letter = Character.toUpperCase(ch);
                int position = 0;
                for (char other : alphabet) {
                    position++;
                    if (other == letter) break;
                }
                piece = String.valueOf(position);
            }
            parts.append(piece);
        }
        return parts.toString();
    }
}
