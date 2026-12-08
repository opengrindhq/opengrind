class Solution {
public:
    int powerThenDivide(int a, int b, int c, int m) {
        if (m == 1) return 0;
        long long result = 1, base = a % m, e = b;
        while (e > 0) {
            if (e & 1) result = result * base % m;
            base = base * base % m;
            e >>= 1;
        }
        // Extended Euclid on (m, c): the tracked coefficient for c ends up as its inverse modulo m.
        long long r0 = m, r1 = c % m, t0 = 0, t1 = 1;
        while (r1 != 0) {
            long long q = r0 / r1;
            long long tmp = r0 - q * r1;
            r0 = r1;
            r1 = tmp;
            tmp = t0 - q * t1;
            t0 = t1;
            t1 = tmp;
        }
        long long inv = ((t0 % m) + m) % m;
        return (int)(result * inv % m);
    }
};
