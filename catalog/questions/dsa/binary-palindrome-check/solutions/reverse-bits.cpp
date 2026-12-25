class Solution {
public:
    bool isBinaryPalindrome(long long n) {
        long long rest = n, backwards = 0;
        while (rest > 0) {
            long long bit = rest % 2;
            backwards = backwards * 2 + bit;
            rest /= 2;
        }
        return backwards == n;
    }
};
