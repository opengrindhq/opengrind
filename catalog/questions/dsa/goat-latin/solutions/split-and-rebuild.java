class Solution {
    public String toGoatLatin(String sentence) {
        String vowels = "aeiouAEIOU";
        String[] words = sentence.split(" ");
        StringBuilder out = new StringBuilder();
        for (int place = 1; place <= words.length; place++) {
            String word = words[place - 1];
            char first = word.charAt(0);
            String base = vowels.indexOf(first) >= 0 ? word : word.substring(1) + first;
            String ending = "ma" + "a".repeat(place);
            String changed = base + ending;
            if (place > 1) {
                out.append(' ');
            }
            out.append(changed);
        }
        return out.toString();
    }
}
