class Solution {
public:
    double myPow(double x, int n) {
        long long exp = n;
        if (exp < 0) {
            x = 1 / x;
            exp = -exp;
        }
        double result = 1;
        for (long long used = 0; used < exp; used++) {
            result *= x;
        }
        return result;
    }
};
