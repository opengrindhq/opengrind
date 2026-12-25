class Solution {
    public int countPalindromicSubsequence(String s) {
        int[] first = new int[26], last = new int[26];
        Arrays.fill(first, -1);
        Arrays.fill(last, -1);
        for (int i = 0; i < s.length(); i++) {
            int letter = s.charAt(i) - 'a';
            if (first[letter] < 0) first[letter] = i;
            last[letter] = i;
        }
        int total = 0;
        for (int letter = 0; letter < 26; letter++) {
            int start = first[letter], end = last[letter];
            boolean[] middles = new boolean[26];
            int count = 0;
            if (end - start >= 2) {
                // Each letter that can sit between the two ends counts once.
                for (int i = start + 1; i < end; i++) {
                    int middle = s.charAt(i) - 'a';
                    if (!middles[middle]) {
                        middles[middle] = true;
                        count++;
                    }
                }
            }
            total += count;
        }
        return total;
    }
}
