class Solution {
    public int minRepairCost(String s, String t) {
        int[] sl = new int[26];
        int[] tl = new int[26];
        for (char c : s.toCharArray()) sl[c - 'a']++;
        for (char c : t.toCharArray()) tl[c - 'a']++;
        for (int i = 0; i < 26; i++) {
            int same = Math.min(sl[i], tl[i]);
            sl[i] -= same;
            tl[i] -= same;
        }
        int sVow = 0, sCon = 0, tVow = 0, tCon = 0;
        for (int i = 0; i < 26; i++) {
            char c = (char) ('a' + i);
            boolean vowel = (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u');
            if (vowel) {
                sVow += sl[i];
                tVow += tl[i];
            } else {
                sCon += sl[i];
                tCon += tl[i];
            }
        }
        int m = sVow + sCon;
        int cross = Math.min(sVow, tCon) + Math.min(sCon, tVow);
        return 2 * m - cross;
    }
}
