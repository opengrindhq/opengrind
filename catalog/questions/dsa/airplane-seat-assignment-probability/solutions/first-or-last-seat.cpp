class Solution {
public:
    double nthPersonGetsNthSeat(int n) {
        if (n == 1) {
            return 1.0;
        }
        // The random picks stop at seat 1 or seat n.
        // At every pick before the last passenger, both are free and equally likely.
        return 0.5;
    }
};
