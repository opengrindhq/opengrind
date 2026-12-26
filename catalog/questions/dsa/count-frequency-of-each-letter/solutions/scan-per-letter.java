class Solution {
    public int[] letterFrequencies(String s) {
        int[] counts = new int[26];
        for (int i = 0; i < 26; i++) {
            char letter = (char) ('a' + i);
            // Read the whole string for this one letter.
            for (char ch : s.toCharArray()) {
                if (ch == letter) counts[i]++;
            }
        }
        return counts;
    }
}
