class Solution {
    private static final long MOD = 1000000007L;

    public int findGoodStrings(int n, String s1, String s2, String evil) {
        long good = 0;
        String upcoming = s1;
        while (true) {
            String word = upcoming;
            int at = word.indexOf(evil); // where evil starts in word, or -1
            if (at < 0) {
                good++;
            }
            if (word.compareTo(s2) >= 0) {
                break;
            }
            // The next string in order: raise the last letter that isn't z, and turn every z after it into a.
            char[] letters = word.toCharArray();
            int last = n - 1;
            while (letters[last] == 'z') {
                letters[last] = 'a';
                last--;
            }
            letters[last]++;
            upcoming = new String(letters);
        }
        return (int) (good % MOD);
    }
}
