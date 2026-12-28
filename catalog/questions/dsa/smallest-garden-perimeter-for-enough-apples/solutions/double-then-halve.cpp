class Solution {
public:
    long long minimumPerimeter(long long neededApples) {
        long long low = 1, high = 1;
        long long apples = 12;  // what a plot of half-width 1 holds
        while (apples < neededApples) {
            low = high + 1;  // high is too small, so the answer is above it
            high = 2 * high;
            apples = 2 * high * (high + 1) * (2 * high + 1);
        }
        while (low < high) {
            long long mid = (low + high) / 2;
            long long held = 2 * mid * (mid + 1) * (2 * mid + 1);
            if (held >= neededApples) {
                high = mid;  // mid is enough, and it may be the smallest
            } else {
                low = mid + 1;
            }
        }
        return 8 * low;
    }
};
