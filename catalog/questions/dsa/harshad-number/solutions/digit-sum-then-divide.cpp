class Solution {
public:
    int sumOfTheDigitsOfHarshadNumber(int x) {
        int digitSum = 0;
        for (int rest = x; rest > 0; rest /= 10) {
            digitSum += rest % 10;
        }
        return x % digitSum == 0 ? digitSum : -1;
    }
};
