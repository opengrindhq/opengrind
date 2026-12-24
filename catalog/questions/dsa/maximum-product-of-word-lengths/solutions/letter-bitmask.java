class Solution {
    public int maxProduct(String[] words) {
        int n = words.length;
        int[] masks = new int[n];
        for (int i = 0; i < n; i++) {
            int mask = 0;
            for (int k = 0; k < words[i].length(); k++) {
                mask |= 1 << (words[i].charAt(k) - 'a');
            }
            masks[i] = mask;
        }
        int best = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int left = masks[i];
                int right = masks[j];
                int both = left & right;
                if (both == 0) {
                    int score = words[i].length() * words[j].length();
                    best = Math.max(best, score);
                }
            }
        }
        return best;
    }
}
