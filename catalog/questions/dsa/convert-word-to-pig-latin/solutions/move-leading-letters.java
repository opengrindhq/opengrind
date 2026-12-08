class Solution {
    public String convertWord(String word) {
        int start = 0;
        while (start < word.length() && !Character.isLetter(word.charAt(start))) start++;
        int end = word.length();
        while (end > start && !Character.isLetter(word.charAt(end - 1))) end--;
        String core = word.substring(start, end);
        int i = 0;
        while (i < core.length() && "aeiou".indexOf(Character.toLowerCase(core.charAt(i))) < 0) i++;
        String suffix = i == 0 ? "way" : "ay";
        return word.substring(0, start) + core.substring(i) + core.substring(0, i) + suffix + word.substring(end);
    }
}
