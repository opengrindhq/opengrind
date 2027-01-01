class Solution {
    public String convertWord(String word) {
        int start = 0;
        while (start < word.length() && !Character.isLetter(word.charAt(start))) start++;
        int end = word.length();
        while (end > start && !Character.isLetter(word.charAt(end - 1))) end--;
        String core = word.substring(start, end);
        String turned = core;
        int moved = 0;
        while (moved < turned.length() && "aeiou".indexOf(Character.toLowerCase(turned.charAt(0))) < 0) {
            turned = turned.substring(1) + turned.charAt(0);
            moved++;
        }
        String suffix = moved == 0 ? "way" : "ay";
        String answer = word.substring(0, start) + turned + suffix + word.substring(end);
        return answer;
    }
}
