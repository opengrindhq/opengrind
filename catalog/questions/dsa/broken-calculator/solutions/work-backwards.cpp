using namespace std;

class Solution {
public:
    int brokenCalc(int startValue, int target) {
        long long value = target;
        int steps = 0;
        while (value > startValue) {
            steps++;
            if (value % 2 == 1) {
                // A double is never odd, so the last press was a subtract. Undo it.
                value += 1;
            } else {
                // Undo a double. Any adds can wait: they are cheaper after the halving.
                value /= 2;
            }
        }
        // Now the target is no bigger than the start, and only subtracts go down.
        int gap = (int)(startValue - value);
        int presses = steps + gap;
        return presses;
    }
};
