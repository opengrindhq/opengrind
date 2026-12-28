class Solution {
    public int maxProduct(String s) {
        int n = s.length();
        int full = (1 << n) - 1;
        // best[mask]: the longest palindrome made only from the positions in mask.
        int[] best = new int[1 << n];
        for (int mask = 0; mask <= full; mask++) {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < n; i++)
                if (((mask >> i) & 1) == 1) builder.append(s.charAt(i));
            String letters = builder.toString();
            String backward = new StringBuilder(letters).reverse().toString();
            int length = letters.equals(backward) ? letters.length() : 0;
            best[mask] = length;
        }
        // Pass each value on to every larger set that contains it.
        for (int i = 0; i < n; i++) {
            int bit = 1 << i;
            for (int bigger = 0; bigger <= full; bigger++) {
                if ((bigger & bit) != 0) {
                    int smaller = bigger ^ bit;
                    int longest = Math.max(best[bigger], best[smaller]);
                    best[bigger] = longest;
                }
            }
        }
        // The second palindrome must avoid the first one's positions, so pair each set with what is left.
        int answer = 0;
        for (int first = 0; first <= full; first++) {
            int rest = full ^ first;
            int product = best[first] * best[rest];
            answer = Math.max(answer, product);
        }
        return answer;
    }
}
