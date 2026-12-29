using namespace std;

class Solution {
public:
    int maxNiceDivisors(int primeFactors) {
        const long long mod = 1000000007LL;
        // best[b] is the true count for b prime factors, with no remainder taken, so counts can be compared.
        // With none left to share there is one way to go on: stop. A true count fits 64 bits up to b = 119.
        vector<long long> best = {1};
        for (int budget = 1; budget <= primeFactors; budget++) {
            // The first prime takes `power` of the factors. The other primes share what is left: their best is rest.
            vector<long long> counts;
            for (int power = 1; power <= budget; power++) {
                long long rest = best[budget - power];
                counts.push_back(power * rest);
            }
            long long most = *max_element(counts.begin(), counts.end());
            best.push_back(most);
        }
        return (int)(best[primeFactors] % mod);
    }
};
