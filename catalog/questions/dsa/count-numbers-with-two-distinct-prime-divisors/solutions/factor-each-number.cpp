#include <vector>
using namespace std;

class Solution {
public:
    int countTwoPrimeDivisors(int n) {
        int answer = 0;
        for (int k = 2; k <= n; k++) {
            vector<int> primes;
            int rest = k;
            for (int p = 2; p * p <= rest; p++) {
                if (rest % p == 0) {
                    primes.push_back(p);
                    while (rest % p == 0) rest /= p;
                }
            }
            // No smaller prime divides what is left, so it is prime too.
            if (rest > 1) primes.push_back(rest);
            if (primes.size() == 2) answer++;
        }
        return answer;
    }
};
