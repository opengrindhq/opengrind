class Solution {
public:
    int integerReplacement(int n) {
        // A long long holds n + 1 when n is 2^31 - 1.
        long long m = n;
        int steps = 0;
        while (m > 1) {
            if (m % 2 == 0) {
                m /= 2;
            } else {
                // A halving always follows. Going down lands on low, going up on high.
                long long low = m / 2;
                long long high = low + 1;
                if (m == 3 || high % 2 == 1) {
                    m -= 1;
                } else {
                    m += 1;
                }
            }
            steps++;
        }
        return steps;
    }
};
