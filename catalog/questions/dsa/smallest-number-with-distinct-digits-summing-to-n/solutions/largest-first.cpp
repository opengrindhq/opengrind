class Solution {
public:
    int smallestNumberWithDigitSum(int n) {
        int rest = n; // what the digits still have to add up to
        int number = 0;
        int place = 1; // the next digit goes in front of the others, in this place
        for (int digit = 9; digit >= 1; digit--) {
            if (digit <= rest) {
                number += digit * place;
                place *= 10;
                rest -= digit;
            }
        }
        // Digits ran out before the total was reached, or no digit was taken at all.
        if (rest > 0 || number == 0) {
            return -1;
        }
        return number;
    }
};
