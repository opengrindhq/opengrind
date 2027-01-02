class Solution {
public:
    int oddEvenGcd(int n) {
        long long oddSum = 0;
        long long evenSum = 0;
        for (int i = 1; i <= n; i++) {
            long long odd = 2LL * i - 1;
            long long even = 2LL * i;
            oddSum += odd;
            evenSum += even;
        }

        long long a = oddSum;
        long long b = evenSum;
        while (b != 0) {
            long long t = a % b;
            a = b;
            b = t;
        }
        return (int)a;
    }
};
