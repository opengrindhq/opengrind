class Solution {
public:
    int guessNumber(int n) {
        long long lo = 1, hi = n;
        while (true) {
            long long mid = lo + (hi - lo) / 2;
            int r = guess((int)mid);
            if (r == 0) return (int)mid;
            if (r < 0) hi = mid - 1;
            else lo = mid + 1;
        }
    }
};
