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
        int reached = 0;
        while (reached < x) {
            reached += digitSum;
        }
        return reached == x ? digitSum : -1;
    }
};
