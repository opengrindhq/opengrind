class Solution {
    public int minimumTimeToInitialState(String word, int k) {
        int n = word.length();
        for (int t = 1;; t++) {
            int shift = t * k;
            if (shift >= n || word.substring(shift).equals(word.substring(0, n - shift))) {
                return t;
            }
        }
    }
}
