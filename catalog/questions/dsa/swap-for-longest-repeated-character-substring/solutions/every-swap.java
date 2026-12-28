class Solution {
    public int maxRepOpt1(String text) {
        char[] letters = text.toCharArray();
        int n = letters.length;
        int best = 0;
        for (int i = 0; i < n; i++) {
            int[] runs = new int[n]; // runs[j]: the longest run after swapping positions i and j
            int top = 0;
            for (int j = i; j < n; j++) { // j == i leaves the text as it is
                swap(letters, i, j);
                int length = 0;
                for (int at = 0; at < n; at++) {
                    if (at > 0 && letters[at] == letters[at - 1]) length++;
                    else length = 1;
                    runs[j] = Math.max(runs[j], length);
                }
                swap(letters, i, j); // swap back
                top = Math.max(top, runs[j]);
            }
            best = Math.max(best, top);
        }
        return best;
    }

    private void swap(char[] letters, int i, int j) {
        char held = letters[i];
        letters[i] = letters[j];
        letters[j] = held;
    }
}
