import java.util.ArrayDeque;

class Solution {
    public long maxProduct(String s) {
        int n = s.length();
        long[] left = bestPrefix(s);
        long[] right = bestPrefix(new StringBuilder(s).reverse().toString());
        long best = 0;
        for (int j = 0; j + 1 < n; j++) {
            // The first piece stays in s[0..j]. The second stays in s[j+1..n-1], the first n - 1 - j letters read backwards.
            int back = n - 2 - j;
            long product = left[j] * right[back];
            best = Math.max(best, product);
        }
        return best;
    }

    // out[e]: the longest odd palindrome lying entirely inside text[0..e]
    private long[] bestPrefix(String text) {
        int m = text.length();
        // spread[c]: how many odd palindromes are centred at c. The longest covers spread[c] - 1 letters on each side.
        int[] spread = new int[m];
        // text[lo..hi]: the palindrome found so far that ends furthest right
        int lo = 0, hi = -1;
        for (int i = 0; i < m; i++) {
            int known = 1;
            if (i <= hi) {
                int mirror = lo + hi - i;
                int copied = spread[mirror], room = hi - i + 1;
                known = Math.min(copied, room);
            }
            int k = known;
            while (i - k >= 0 && i + k < m && text.charAt(i - k) == text.charAt(i + k)) k++;
            spread[i] = k;
            int first = i - k + 1, last = i + k - 1;
            if (last > hi) {
                lo = first;
                hi = last;
            }
        }

        // reach[c]: the last place that a palindrome centred at c covers
        int[] reach = new int[m];
        for (int c = 0; c < m; c++) reach[c] = c + spread[c] - 1;
        // The smallest centre that still reaches e gives the longest palindrome ending at e.
        ArrayDeque<Integer> window = new ArrayDeque<>();
        long[] out = new long[m];
        for (int e = 0; e < m; e++) {
            window.addLast(e);
            while (reach[window.peekFirst()] < e) window.pollFirst();
            int center = window.peekFirst();
            int start = 2 * center - e;
            long length = e - start + 1;
            long top = e > 0 ? Math.max(out[e - 1], length) : length;
            out[e] = top;
        }
        return out;
    }
}
