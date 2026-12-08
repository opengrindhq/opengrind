class Solution {
    public String toGoatLatin(String sentence) {
        String[] words = sentence.split(" ");
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            String changed;
            if ("aeiouAEIOU".indexOf(word.charAt(0)) >= 0) {
                changed = word + "ma";
            } else {
                changed = word.substring(1) + word.charAt(0) + "ma";
            }
            if (i > 0) {
                result.append(' ');
            }
            result.append(changed);
            for (int k = 0; k <= i; k++) {
                result.append('a');
            }
        }
        return result.toString();
    }
}
