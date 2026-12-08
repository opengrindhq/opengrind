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
            if (first[letter] < 0 || last[letter] - first[letter] < 2) continue;
            // Each letter that can sit between the two ends counts once.
            boolean[] seen = new boolean[26];
            for (int i = first[letter] + 1; i < last[letter]; i++) {
                int middle = s.charAt(i) - 'a';
                if (!seen[middle]) {
                    seen[middle] = true;
                    total++;
                }
            }
        }
        return total;
    }
}
