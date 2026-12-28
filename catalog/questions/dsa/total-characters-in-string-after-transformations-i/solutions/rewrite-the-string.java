class Solution {
    public int lengthAfterTransformations(String s, int t) {
        final int MOD = 1_000_000_007;
        StringBuilder now = new StringBuilder(s);
        int size = 0;
        for (int step = 1; step <= t; step++) {
            StringBuilder after = new StringBuilder();
            size = 0;
            for (int i = 0; i < now.length(); i++) {
                char letter = now.charAt(i);
                if (letter == 'z') {
                    after.append('a');
                    after.append('b');
                } else {
                    after.append((char) (letter + 1));
                }
                size = after.length();
            }
            // Every letter changed at once, so the new string replaces the old one whole.
            now = after;
        }
        return size % MOD;
    }
}
