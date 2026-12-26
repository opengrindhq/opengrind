class Solution {
public:
    bool confusingNumber(int n) {
        // What each digit reads as after the turn, or -1 when it can't be turned.
        int turn[10] = {0, 1, -1, -1, -1, -1, 9, -1, 8, 6};
        long long turned = 0;
        int rest = n;
        while (rest > 0) {
            int digit = rest % 10;
            int reads = turn[digit];
            if (reads < 0) return false;
            // Times ten moves the digits already there one place left, so this one fits on the right.
            turned = turned * 10 + reads;
            rest /= 10;
        }
        return turned != n;
    }
};
