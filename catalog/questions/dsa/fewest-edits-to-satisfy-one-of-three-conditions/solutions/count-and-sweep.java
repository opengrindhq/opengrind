class Solution {
    public int minCharacters(String a, String b) {
        int[] countA = new int[26];
        int[] countB = new int[26];
        for (char ch : a.toCharArray()) countA[ch - 'a']++;
        for (char ch : b.toCharArray()) countB[ch - 'a']++;
        int lenA = a.length(), lenB = b.length();
        int best = lenA + lenB;
        for (int x = 0; x < 26; x++) {
            best = Math.min(best, (lenA - countA[x]) + (lenB - countB[x]));
        }
        int atOrBelowA = 0, atOrBelowB = 0;
        for (int c = 0; c < 25; c++) {
            atOrBelowA += countA[c];
            atOrBelowB += countB[c];
            best = Math.min(best, (lenA - atOrBelowA) + atOrBelowB);
            best = Math.min(best, (lenB - atOrBelowB) + atOrBelowA);
        }
        return best;
    }
}
