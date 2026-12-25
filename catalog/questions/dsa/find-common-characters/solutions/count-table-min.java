class Solution {
    public List<String> commonChars(String[] words) {
        int[] least = countLetters(words[0]);  // the fewest copies of each letter in any word so far
        for (int w = 1; w < words.length; w++) {
            int[] here = countLetters(words[w]);
            for (int i = 0; i < 26; i++) least[i] = Math.min(least[i], here[i]);
        }
        List<String> answer = new ArrayList<>();
        for (int i = 0; i < 26; i++) {
            String letter = String.valueOf((char) ('a' + i));
            for (int t = 0; t < least[i]; t++) answer.add(letter);
        }
        return answer;
    }

    private int[] countLetters(String word) {
        int[] table = new int[26];
        for (int k = 0; k < word.length(); k++) table[word.charAt(k) - 'a']++;
        return table;
    }
}
