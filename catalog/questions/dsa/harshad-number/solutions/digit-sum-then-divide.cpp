class Solution {
public:
    int sumOfTheDigitsOfHarshadNumber(int x) {
        int digitSum = 0;
        int rest = x;
        while (rest > 0) {
            int digit = rest % 10;
            digitSum += digit;
            rest /= 10;
        }
        int leftOver = x % digitSum;
        return leftOver == 0 ? digitSum : -1;
    }
};
