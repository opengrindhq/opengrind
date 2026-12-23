class Solution {
public:
    int mySqrt(int x) {
        long long low = 0, high = x, answer = 0;
        while (low <= high) {
            long long mid = (low + high) / 2;
            long long square = mid * mid;
            if (square <= x) {
                answer = mid;
                low = mid + 1;
            } else {
                high = mid - 1;
            }
        }
        return (int)answer;
    }
};
