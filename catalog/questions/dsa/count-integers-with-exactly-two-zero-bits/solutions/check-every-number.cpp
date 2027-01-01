class Solution {
public:
    int countExactlyTwoZeroBits(int low, int high) {
        int count = 0;
        for (int x = low; x <= high; x++) {
            string binary;
            for (int rest = x; rest > 0; rest /= 2) {
                binary = char('0' + rest % 2) + binary;
            }
            int zeros = 0;
            for (char digit : binary) {
                if (digit == '0') {
                    zeros++;
                }
            }
            if (zeros == 2) {
                count++;
            }
        }
        return count;
    }
};
