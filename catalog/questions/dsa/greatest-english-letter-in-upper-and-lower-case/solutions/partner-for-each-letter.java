class Solution {
    public String greatestLetter(String s) {
        String best = "";
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            String upper = String.valueOf(Character.toUpperCase(ch));
            char other = Character.isUpperCase(ch) ? Character.toLowerCase(ch) : Character.toUpperCase(ch);
            int at = s.indexOf(other);
            if (at >= 0 && upper.compareTo(best) > 0) best = upper;
        }
        return best;
    }
}
