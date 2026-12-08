class Solution {
    public int numMatchingSubseq(String s, String[] words) {
        // waiting[c]: {word index, how many letters matched so far} for each word that needs the letter c next.
        List<int[]>[] waiting = new ArrayList[26];
        for (int c = 0; c < 26; c++) {
            waiting[c] = new ArrayList<>();
        }
        for (int w = 0; w < words.length; w++) {
            waiting[words[w].charAt(0) - 'a'].add(new int[] {w, 0});
        }
        int count = 0;
        for (char ch : s.toCharArray()) {
            List<int[]> moving = waiting[ch - 'a'];
            waiting[ch - 'a'] = new ArrayList<>();
            for (int[] item : moving) {
                int w = item[0];
                int matched = item[1] + 1;
                if (matched == words[w].length()) {
                    count++;
                } else {
                    waiting[words[w].charAt(matched) - 'a'].add(new int[] {w, matched});
                }
            }
        }
        return count;
    }
}
