class Solution {
public:
    int oddEvenGcd(int n) {
        long long a = (long long)n * n;
        long long b = (long long)n * (n + 1);
        while (b != 0) {
            long long t = a % b;
            a = b;
            b = t;
        }
        return (int)a;
    }
};
