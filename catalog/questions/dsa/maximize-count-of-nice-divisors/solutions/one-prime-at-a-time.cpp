using namespace std;

class Solution {
public:
    int maxNiceDivisors(int primeFactors) {
        const long long mod = 1000000007LL;
        long long left = primeFactors;
        long long count = 1;
        long long total = left;  // one prime takes every factor
        while (left > 4) {
            // This prime gets the power 3. What is left moves on to the next prime.
            const int power = 3;
            count = count * power % mod;
            left -= power;
            total = count * left % mod;
        }
        return (int)total;
    }
};
