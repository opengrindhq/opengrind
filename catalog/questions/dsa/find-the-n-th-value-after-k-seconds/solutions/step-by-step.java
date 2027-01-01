import java.util.Arrays;

class Solution {
    public int valueAfterKSeconds(int n, int k) {
        final long MOD = 1000000007L;
        long[] cells = new long[n];
        Arrays.fill(cells, 1);
        for (int second = 1; second <= k; second++) {
            long total = 0;
            for (int i = 0; i < n; i++) {
                long left = total; // the cells before this one, already added up
                long own = cells[i]; // this cell's value before this second
                total = (left + own) % MOD;
                cells[i] = total;
            }
        }
        return (int) cells[n - 1];
    }
}
