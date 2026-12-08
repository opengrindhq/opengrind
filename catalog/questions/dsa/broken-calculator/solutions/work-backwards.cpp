using namespace std;

class Solution {
public:
    int brokenCalc(int startValue, int target) {
        long long value = target;
        int steps = 0;
        while (value > startValue) {
            // An odd target can only come from adding one; an even target can come from a double, so halve it.
            if (value % 2 == 1) {
                value += 1;
            } else {
                value /= 2;
            }
            steps++;
        }
        // Below the start, the only way left is to subtract the gap.
        return steps + (int)(startValue - value);
    }
};
