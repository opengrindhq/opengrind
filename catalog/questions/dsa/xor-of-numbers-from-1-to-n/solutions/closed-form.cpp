class Solution {
public:
    int xorUpTo(int n) {
        int r = n % 4;
        if (r == 0) return n;
        if (r == 1) return 1;
        if (r == 2) return n + 1;
        return 0;
    }
};
