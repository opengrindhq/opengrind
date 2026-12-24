class Solution {
public:
    int trailingZeroes(int n) {
        int total = 0;
        for (int number = 1; number <= n; number++) {
            int rest = number;
            while (rest % 5 == 0) {  // a number like 25 holds more than one 5
                total++;
                rest /= 5;
            }
        }
        return total;
    }
};
