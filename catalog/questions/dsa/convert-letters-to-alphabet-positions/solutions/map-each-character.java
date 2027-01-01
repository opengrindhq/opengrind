class Solution {
    public String convertLetters(String s) {
        int base = 'A';
        StringBuilder parts = new StringBuilder();
        for (char ch : s.toCharArray()) {
            String piece;
            if (Character.isDigit(ch)) {
                piece = String.valueOf(ch);
            } else {
                // The codes of A to Z follow each other, so the gap from A is the number of letters after A.
                int code = Character.toUpperCase(ch);
                int gap = code - base;
                int position = gap + 1;
                piece = String.valueOf(position);
            }
            parts.append(piece);
        }
        return parts.toString();
    }
}
