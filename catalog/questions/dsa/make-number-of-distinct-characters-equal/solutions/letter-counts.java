class Solution {
    public boolean isItPossible(String word1, String word2) {
        int[] count1 = new int[26];
        int[] count2 = new int[26];
        for (char ch : word1.toCharArray()) count1[ch - 'a']++;
        for (char ch : word2.toCharArray()) count2[ch - 'a']++;
        int distinct1 = 0, distinct2 = 0;
        for (int c = 0; c < 26; c++) {
            if (count1[c] > 0) distinct1++;
            if (count2[c] > 0) distinct2++;
        }
        for (int out1 = 0; out1 < 26; out1++) {
            if (count1[out1] == 0) continue;
            for (int out2 = 0; out2 < 26; out2++) {
                if (count2[out2] == 0) continue;
                if (out1 == out2) {
                    if (distinct1 == distinct2) return true;
                    continue;
                }
                int new1 = distinct1 - (count1[out1] == 1 ? 1 : 0) + (count1[out2] == 0 ? 1 : 0);
                int new2 = distinct2 - (count2[out2] == 1 ? 1 : 0) + (count2[out1] == 0 ? 1 : 0);
                if (new1 == new2) return true;
            }
        }
        return false;
    }
}
