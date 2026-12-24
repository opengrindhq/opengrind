class Solution {
    public boolean closeStrings(String word1, String word2) {
        int[] count1 = countLetters(word1);
        int[] count2 = countLetters(word2);
        boolean sameLetters = true;
        for (int i = 0; i < 26; i++) {
            if ((count1[i] == 0) != (count2[i] == 0)) sameLetters = false;
        }
        if (!sameLetters) return false;  // no move brings in a letter the word doesn't have
        // An exchange trades counts between letters, so which letter owns a count doesn't matter.
        int[] sorted1 = count1.clone();
        int[] sorted2 = count2.clone();
        Arrays.sort(sorted1);
        Arrays.sort(sorted2);
        boolean sameCounts = Arrays.equals(sorted1, sorted2);
        return sameCounts;
    }

    private int[] countLetters(String word) {
        int[] count = new int[26];  // one slot for each letter, a to z
        for (int i = 0; i < word.length(); i++) count[word.charAt(i) - 'a']++;
        return count;
    }
}
