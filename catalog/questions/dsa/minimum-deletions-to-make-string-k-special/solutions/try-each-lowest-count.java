class Solution {
    public int minimumDeletions(String word, int k) {
        int[] freq = new int[26];
        for (char ch : word.toCharArray()) {
            freq[ch - 'a']++;
        }
        int best = word.length();
        for (int low : freq) {
            if (low == 0) continue;
            int cap = low + k; // the most copies any letter may keep
            int removed = 0;
            int trimmed = 0;
            for (int c : freq) {
                if (c < low) {
                    removed += c; // too rare to keep: delete the whole letter
                } else {
                    trimmed += Math.max(0, c - cap); // trim down to the cap
                }
            }
            int cost = removed + trimmed;
            best = Math.min(best, cost);
        }
        return best;
    }
}
