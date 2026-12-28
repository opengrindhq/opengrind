class Solution {
public:
    int totient(int n) {
        int count = 0;
        for (int k = 1; k <= n; k++) {
            int shared = gcd(k, n); // the largest number that divides both
            if (shared == 1) count++;
        }
        return count;
    }

private:
    int gcd(int a, int b) {
        while (b != 0) {
            int rest = a % b;
            a = b;
            b = rest;
        }
        return a;
    }
};
