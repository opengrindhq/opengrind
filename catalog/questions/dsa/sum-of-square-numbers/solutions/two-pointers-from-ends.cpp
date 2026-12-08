class Solution {
public:
    bool judgeSquareSum(int c) {
        long long a = 0, b = 0;
        while ((b + 1) * (b + 1) <= c) b++;
        while (a <= b) {
            long long total = a * a + b * b;
            if (total == c) return true;
            if (total < c) a++;
            else b--;
        }
        return false;
    }
};
