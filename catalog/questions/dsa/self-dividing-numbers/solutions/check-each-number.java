class Solution {
    public int[] selfDividingNumbers(int left, int right) {
        int[] result = new int[right - left + 1];
        int count = 0;
        for (int n = left; n <= right; n++) {
            boolean ok = true;
            for (int m = n; m > 0 && ok; m /= 10) {
                int d = m % 10;
                if (d == 0 || n % d != 0) {
                    ok = false;
                }
            }
            if (ok) {
                result[count++] = n;
            }
        }
        return Arrays.copyOf(result, count);
    }
}
