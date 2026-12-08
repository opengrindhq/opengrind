class Solution {
public:
    int clumsy(int n) {
        long long total = 0, current = n, sign = 1;
        for (int step = 0; step < n - 1; step++) {
            long long k = n - 1 - step;
            switch (step % 4) {
                case 0:
                    current *= k;
                    break;
                case 1:
                    current /= k;
                    break;
                case 2:
                    total += sign * current;
                    current = k;
                    sign = 1;
                    break;
                default:
                    total += sign * current;
                    current = k;
                    sign = -1;
                    break;
            }
        }
        return (int)(total + sign * current);
    }
};
