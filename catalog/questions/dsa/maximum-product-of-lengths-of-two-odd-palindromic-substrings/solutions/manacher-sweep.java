import java.util.ArrayDeque;

class Solution {
    public long maxProduct(String s) {
        int n = s.length();
        long[] left = bestPrefix(s);
        long[] right = bestPrefix(new StringBuilder(s).reverse().toString());
        long best = 0;
        for (int j = 0; j + 1 < n; j++) {
            best = Math.max(best, left[j] * right[n - 2 - j]);
        }
        return best;
    }

    // out[i]: longest odd palindrome lying entirely inside text[0..i]
    private long[] bestPrefix(String text) {
        int m = text.length();
        int[] spread = new int[m];  // odd palindromes centred at c; the longest has radius spread[c] - 1
        int lo = 0, hi = -1;
        for (int i = 0; i < m; i++) {
            int k = i > hi ? 1 : Math.min(spread[lo + hi - i], hi - i + 1);
            while (i - k >= 0 && i + k < m && text.charAt(i - k) == text.charAt(i + k)) k++;
            spread[i] = k;
            if (i + k - 1 > hi) {
                lo = i - k + 1;
                hi = i + k - 1;
            }
        }
        int[] reach = new int[m];
        for (int c = 0; c < m; c++) reach[c] = c + spread[c] - 1;
        long[] out = new long[m];
        ArrayDeque<Integer> window = new ArrayDeque<>();
        long top = 0;
        for (int e = 0; e < m; e++) {
            window.addLast(e);
            while (reach[window.peekFirst()] < e) window.pollFirst();
            top = Math.max(top, 2L * (e - window.peekFirst()) + 1);
            out[e] = top;
        }
        return out;
    }
}
