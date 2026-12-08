class Solution {
public:
    double nthPersonGetsNthSeat(int n) {
        if (n == 1) {
            return 1.0;
        }
        // Every displaced passenger ends up in seat 1 or seat n, and those two are equally likely.
        return 0.5;
    }
};
