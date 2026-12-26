class Solution {
    public int primePalindrome(int n) {
        int m = n;
        while (true) {
            String text = String.valueOf(m);
            if (isPrime(m) && text.equals(new StringBuilder(text).reverse().toString())) {
                return m;
            }
            m++;
        }
    }

    private boolean isPrime(int x) {
        if (x < 2) {
            return false;
        }
        for (int d = 2; d < x; d++) {
            if (x % d == 0) {
                return false;
            }
        }
        return true;
    }
}
