class Solution {
public:
    int nthTerm(int n) {
        if (n % 2 == 1) {
            return 1 << ((n - 1) / 2);
        }
        int value = 1;
        for (int i = 0; i < n / 2 - 1; i++) {
            value *= 3;
        }
        return value;
    }
};
