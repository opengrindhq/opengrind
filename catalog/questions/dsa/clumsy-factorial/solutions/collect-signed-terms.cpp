class Solution {
public:
    int clumsy(int n) {
        long long total = 0;    // the sum of the terms that are finished
        long long current = n;  // the open term, still able to take a multiply or divide
        long long sign = 1;     // the sign in front of the open term
        for (int step = 0; step < n - 1; step++) {
            long long k = n - 1 - step;  // the next number
            int op = step % 4;           // the operator in front of it
            if (op == 0) {
                current *= k;
            } else if (op == 1) {
                current /= k;
            } else if (op == 2) {
                // A plus: the open term is finished, and k starts a new one.
                total += sign * current;
                current = k;
                sign = 1;
            } else {
                // A minus: the same, but the new term will be subtracted.
                total += sign * current;
                current = k;
                sign = -1;
            }
        }
        return (int)(total + sign * current);
    }
};
