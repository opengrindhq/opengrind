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
            String chars = builder.toString();
            String reversed = new StringBuilder(chars).reverse().toString();
            if (chars.equals(reversed)) best[mask] = chars.length();
        }
        // Pass each value on to every larger set that contains it.
        for (int i = 0; i < n; i++) {
            int bit = 1 << i;
            for (int mask = 0; mask <= full; mask++)
                if ((mask & bit) != 0) best[mask] = Math.max(best[mask], best[mask ^ bit]);
        }
        int answer = 0;
        for (int mask = 0; mask <= full; mask++)
            answer = Math.max(answer, best[mask] * best[full ^ mask]);
        return answer;
    }
}
