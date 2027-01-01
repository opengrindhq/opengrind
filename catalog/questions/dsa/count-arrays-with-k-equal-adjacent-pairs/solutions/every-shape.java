import java.util.Arrays;

class Solution {
    public int countGoodArrays(int n, int m, int k) {
        final long MOD = 1_000_000_007L;
        long total = 0;
        // copies: the k positions, from 2 to n, that repeat the value before them.
        int[] copies = new int[k];
        for (int i = 0; i < k; i++) copies[i] = i + 2;
        while (true) {
            // options: how many values each position can take.
            long[] options = new long[n];
            Arrays.fill(options, m - 1);
            options[0] = m;
            for (int position : copies) options[position - 1] = 1;
            long fills = 1;
            for (long choices : options) fills = fills * choices % MOD;
            total = (total + fills) % MOD;
            // Move to the next choice of positions, or stop after the last one.
            int i = k - 1;
            while (i >= 0 && copies[i] == n - k + 1 + i) i--;
            if (i < 0) return (int) total;
            copies[i]++;
            for (int j = i + 1; j < k; j++) copies[j] = copies[j - 1] + 1;
        }
    }
}
