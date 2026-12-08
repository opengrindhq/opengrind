#include <vector>
using namespace std;

class Solution {
public:
    int countSmoothMultiples(int n, int d) {
        int primes[3] = {2, 3, 5};
        int exps[3] = {0, 0, 0};
        for (int i = 0; i < 3; i++) {
            while (d % primes[i] == 0) {
                d /= primes[i];
                exps[i]++;
            }
        }
        if (d != 1) return 0;
        auto power = [](long long base, int e) {
            long long r = 1;
            for (int i = 0; i < e; i++) r *= base;
            return r;
        };
        long long limit = n;
        long long total = 0;
        for (long long p2 = power(2, exps[0]); p2 <= limit; p2 *= 2) {
            for (long long p3 = p2 * power(3, exps[1]); p3 <= limit; p3 *= 3) {
                for (long long p5 = p3 * power(5, exps[2]); p5 <= limit; p5 *= 5) {
                    total++;
                }
            }
        }
        return (int)total;
    }
};
