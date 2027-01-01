class Solution {
    public int minOperations(String s, char[] letters, int k) {
        boolean[] allowed = new boolean[26];
        for (char c : letters) allowed[c - 'a'] = true;
        int n = s.length(), total = 0;
        for (int r = 0; r < k; r++) {
            int[] count = new int[26];
            int size = 0;
            for (int i = r; i < n; i += k) {
                count[s.charAt(i) - 'a']++;
                size++;
            }
            int best = 0;
            for (int c = 0; c < 26; c++)
                if (allowed[c]) best = Math.max(best, count[c]);
            int changes = size - best;
            total += changes;
        }
        return total;
    }
}
