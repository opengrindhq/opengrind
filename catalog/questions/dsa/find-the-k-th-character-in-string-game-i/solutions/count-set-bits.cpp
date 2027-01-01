class Solution {
public:
    char kthCharacter(int k) {
        int rest = k - 1;  // the place, counted from 0
        int shifts = 0;
        while (rest > 0) {
            int digit = rest & 1;  // the last binary digit
            shifts += digit;
            rest >>= 1;  // drop that digit
        }
        return (char)('a' + shifts % 26);
    }
};
