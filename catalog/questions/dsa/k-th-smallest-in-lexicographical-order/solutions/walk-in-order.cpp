class Solution {
public:
    int findKthNumber(int n, int k) {
        // Step through the dictionary order one number at a time, k - 1 times.
        long long cur = 1;
        for (int move = 1; move < k; move++) {
            long long child = cur * 10;
            if (child <= n) {
                cur = child;  // the first longer number that starts with cur
            } else {
                if (cur >= n) cur /= 10;  // n itself has no next neighbour, so drop its last digit
                cur++;
                while (cur % 10 == 0) cur /= 10;  // adding one carried, so drop the zeros it made
            }
        }
        return (int)cur;
    }
};
