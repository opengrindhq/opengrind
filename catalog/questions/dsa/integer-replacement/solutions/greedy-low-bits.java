class Solution {
    public int integerReplacement(int n) {
        // A long holds n + 1 when n is Integer.MAX_VALUE.
        long m = n;
        int steps = 0;
        while (m > 1) {
            if (m % 2 == 0) {
                m /= 2;
            } else {
                // A halving always follows. Going down lands on low, going up on high.
                long low = m / 2;
                long high = low + 1;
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
}
