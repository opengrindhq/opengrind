class Solution {
    public int minimumDeletions(String word, int k) {
        int[] freq = new int[26];
        for (char ch : word.toCharArray()) {
            freq[ch - 'a']++;
        }
        int best = word.length();
        for (int low : freq) {
            if (low == 0) continue;
            int cost = 0;
            for (int c : freq) {
                if (c == 0) continue;
                cost += c < low ? c : Math.max(0, c - low - k);
            }
            best = Math.min(best, cost);
        }
        return best;
    }
}
