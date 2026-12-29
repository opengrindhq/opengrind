class Solution {
    public int numberOfBeautifulIntegers(int low, int high, int k) {
        int count = 0;
        for (int x = low; x <= high; x++) {
            if (x % k != 0) {
                continue;
            }
            String digits = Integer.toString(x);
            int even = 0;
            for (char ch : digits.toCharArray()) {
                if ((ch - '0') % 2 == 0) {
                    even++;
                }
            }
            int odd = digits.length() - even;
            if (even == odd) {
                count++;
            }
        }
        return count;
    }
}
