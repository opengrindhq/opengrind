class Solution {
    public String capitalizeTitle(String title) {
        String[] words = title.split(" ");
        StringBuilder fixed = new StringBuilder();
        for (int i = 0; i < words.length; i++) {
            if (i > 0) fixed.append(' ');
            String word = words[i];
            String changed;
            if (word.length() <= 2) {
                changed = word.toLowerCase();
            } else {
                changed = Character.toUpperCase(word.charAt(0)) + word.substring(1).toLowerCase();
            }
            fixed.append(changed);
        }
        return fixed.toString();
    }
}
