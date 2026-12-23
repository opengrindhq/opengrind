class Solution {
    public boolean isPalindrome(int x) {
        if (x < 0 || (x % 10 == 0 && x != 0)) {
            return false;
        }
        int half = 0;
        while (x > half) {
            int digit = x % 10;
            half = half * 10 + digit;
            x /= 10;
        }
        int trimmed = half / 10;
        return x == half || x == trimmed;
    }
}
