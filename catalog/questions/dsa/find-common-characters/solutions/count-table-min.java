class Solution {
    public List<String> commonChars(String[] words) {
        int[] least = countLetters(words[0]);
        for (int w = 1; w < words.length; w++) {
            int[] here = countLetters(words[w]);
            for (int i = 0; i < 26; i++) least[i] = Math.min(least[i], here[i]);
        }
        List<String> answer = new ArrayList<>();
        for (int i = 0; i < 26; i++) {
            for (int t = 0; t < least[i]; t++) answer.add(String.valueOf((char) ('a' + i)));
        }
        return answer;
    }

    private int[] countLetters(String word) {
        int[] table = new int[26];
        for (char ch : word.toCharArray()) table[ch - 'a']++;
        return table;
    }
}
