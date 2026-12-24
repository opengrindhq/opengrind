class Solution {
public:
    int addDigits(int num) {
        while (num >= 10) {
            int rest = num, total = 0;
            while (rest > 0) {
                int digit = rest % 10;
                rest /= 10;
                total += digit;
            }
            num = total;
        }
        return num;
    }
};
