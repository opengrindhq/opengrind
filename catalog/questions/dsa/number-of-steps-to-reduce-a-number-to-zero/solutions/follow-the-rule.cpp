class Solution {
public:
    int numberOfSteps(int num) {
        int steps = 0;
        while (num > 0) {
            int remainder = num % 2;  // 0 when num is even, 1 when it is odd
            if (remainder == 0) num /= 2;
            else num -= 1;
            steps++;
        }
        return steps;
    }
};
