class Solution {
public:
    int getSum(int a, int b) {
        // Unsigned, so shifting a carry out of the top bit is defined: it is dropped.
        unsigned int x = a, y = b;
        while (y != 0) {
            unsigned int total = x ^ y;
            unsigned int carry = (x & y) << 1;
            x = total;
            y = carry;
        }
        return (int)x;
    }
};
