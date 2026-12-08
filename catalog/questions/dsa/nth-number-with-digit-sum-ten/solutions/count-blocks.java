class Solution {
    public String nthNumber(int n) {
        long remaining = n;
        long[][] ways = new long[40][11];
        ways[0][0] = 1;
        for (int k = 1; k < 40; k++)
            for (int s = 0; s <= 10; s++)
                for (int d = 0; d <= 9 && d <= s; d++)
                    ways[k][s] += ways[k - 1][s - d];
        int length = 1;
        while (true) {
            long count = 0;
            for (int d = 1; d <= 9; d++) count += ways[length - 1][10 - d];
            if (remaining <= count) break;
            remaining -= count;
            length++;
        }
        StringBuilder digits = new StringBuilder();
        int rem = 10;
        for (int pos = 0; pos < length; pos++) {
            int left = length - pos - 1;
            int start = pos == 0 ? 1 : 0;
            for (int d = start; d <= 9 && d <= rem; d++) {
                long c = ways[left][rem - d];
                if (remaining <= c) {
                    digits.append((char) ('0' + d));
                    rem -= d;
                    break;
                }
                remaining -= c;
            }
        }
        return digits.toString();
    }
}
