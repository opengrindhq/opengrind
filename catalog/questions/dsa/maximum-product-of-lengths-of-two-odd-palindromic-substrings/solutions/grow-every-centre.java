import java.util.Arrays;

class Solution {
    public long maxProduct(String s) {
        int n = s.length();
        // ends[i], starts[i]: the longest odd palindrome that ends, or starts, at place i. A single letter always does.
        long[] ends = new long[n];
        long[] starts = new long[n];
        Arrays.fill(ends, 1);
        Arrays.fill(starts, 1);
        for (int center = 0; center < n; center++) {
            int radius = 0;
            while (center - radius - 1 >= 0 && center + radius + 1 < n
                    && s.charAt(center - radius - 1) == s.charAt(center + radius + 1)) {
                radius++;
                long length = 2L * radius + 1;
                ends[center + radius] = Math.max(ends[center + radius], length);
                starts[center - radius] = Math.max(starts[center - radius], length);
            }
        }

        // left[i]: the longest inside s[0..i]. right[i]: the longest inside s[i..n-1].
        long[] left = ends.clone();
        for (int i = 1; i < n; i++) left[i] = Math.max(left[i - 1], ends[i]);
        long[] right = starts.clone();
        for (int i = n - 2; i >= 0; i--) right[i] = Math.max(right[i + 1], starts[i]);

        long best = 0;
        for (int cut = 0; cut + 1 < n; cut++) {
            // The first piece stays in s[0..cut], the second in s[cut+1..n-1].
            long before = left[cut], after = right[cut + 1];
            long product = before * after;
            best = Math.max(best, product);
        }
        return best;
    }
}
