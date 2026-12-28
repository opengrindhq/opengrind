class Solution {
public:
    int nthWithoutNine(int n) {
        int result = 0, place = 1;
        while (n > 0) {
            int digit = n % 9;  // left over once the full nines are passed
            result += digit * place;  // read in base ten, so the places are worth 1, 10, 100
            place *= 10;
            n /= 9;  // the full nines, to be split in their turn
        }
        return result;
    }
};
