class Solution {
public:
    int encryptNumber(int n) {
        long long value = 1;
        for (int i = n; i >= 1; i--) {
            int place = (n - i) % 4;
            if (place == 0) value *= i;
            else if (place == 1) value /= i;
            else if (place == 2) value += i;
            else value -= i;
        }
        return (int)value;
    }
};
