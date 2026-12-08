class Solution {
    public String reformat(String s) {
        StringBuilder letters = new StringBuilder();
        StringBuilder digits = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (Character.isDigit(c)) {
                digits.append(c);
            } else {
                letters.append(c);
            }
        }
        if (Math.abs(letters.length() - digits.length()) > 1) {
            return "";
        }
        if (letters.length() < digits.length()) {
            StringBuilder swap = letters;
            letters = digits;
            digits = swap;
        }
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < letters.length(); i++) {
            out.append(letters.charAt(i));
            if (i < digits.length()) {
                out.append(digits.charAt(i));
            }
        }
        return out.toString();
    }
}
