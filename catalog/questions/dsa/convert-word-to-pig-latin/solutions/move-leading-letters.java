class Solution {
    public String convertWord(String word) {
        int start = 0;
        while (start < word.length() && !Character.isLetter(word.charAt(start))) start++;
        int end = word.length();
        while (end > start && !Character.isLetter(word.charAt(end - 1))) end--;
        String core = word.substring(start, end);
        int i = 0;
        while (i < core.length()) {
            char letter = core.charAt(i);
            if ("aeiou".indexOf(Character.toLowerCase(letter)) >= 0) break;
            i++;
        }
        String suffix = i == 0 ? "way" : "ay";
        String front = core.substring(0, i);
        String rest = core.substring(i);
        String answer = word.substring(0, start) + rest + front + suffix + word.substring(end);
        return answer;
    }
}
