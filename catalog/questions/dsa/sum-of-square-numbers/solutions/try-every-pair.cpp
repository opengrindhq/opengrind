class Solution {
public:
    bool judgeSquareSum(int c) {
        long long a = 0;
        while (a * a <= c) {
            long long b = 0;
            while (b * b <= c) {
                long long total = a * a + b * b;
                if (total == c) return true;
                b++;
            }
            a++;
        }
        return false;
    }
};
