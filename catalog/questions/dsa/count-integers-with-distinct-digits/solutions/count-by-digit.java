class Solution {
    public int countDistinctDigitNumbers(int n) {
        String digits = Integer.toString(n);
        int length = digits.length();
        long total = 0;
        for (int size = 1; size < length; size++) {
            total += 9 * arrangements(9, size - 1);
        }
        boolean[] used = new boolean[10];
        int usedCount = 0;
        for (int pos = 0; pos < length; pos++) {
            int current = digits.charAt(pos) - '0';
            int low = pos == 0 ? 1 : 0;
            for (int digit = low; digit < current; digit++) {
                if (!used[digit]) {
                    total += arrangements(10 - usedCount - 1, length - pos - 1);
                }
            }
            if (used[current]) {
                return (int) total;
            }
            used[current] = true;
            usedCount++;
        }
        return (int) total + 1;
    }

    private static long arrangements(int available, int places) {
        long ways = 1;
        for (int step = 0; step < places; step++) {
            if (available - step <= 0) {
                return 0;
            }
            ways *= available - step;
        }
        return ways;
    }
}
