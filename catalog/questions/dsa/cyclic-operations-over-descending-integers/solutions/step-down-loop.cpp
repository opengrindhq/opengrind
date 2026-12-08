class Solution {
public:
    int encryptNumber(int n) {
        long long value = 1;
        for (int i = n; i >= 1; i--) {
            int step = (n - i) % 4;
            if (step == 0) value *= i;
            else if (step == 1) value /= i;
            else if (step == 2) value += i;
            else value -= i;
        }
        return (int)value;
    }
};
