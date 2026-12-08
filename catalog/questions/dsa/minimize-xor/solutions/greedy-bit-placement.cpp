class Solution {
public:
    int minimizeXor(int num1, int num2) {
        int target = __builtin_popcount(num2);
        int x = 0;

        for (int i = 31; i >= 0; i--) {
            if (target > 0 && (num1 & (1 << i))) {
                x |= (1 << i);
                target--;
            }
        }

        for (int i = 0; i < 32; i++) {
            if (target > 0 && !(x & (1 << i))) {
                x |= (1 << i);
                target--;
            }
        }

        return x;
    }
};
