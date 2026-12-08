#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPrime(long long n) {
        if (n < 2) return false;
        for (long long i = 2; i * i <= n; i++) {
            if (n % i == 0) return false;
        }
        return true;
    }

    long long sumLargestPrimes(string s) {
        set<long long> found;
        int n = s.size();
        for (int i = 0; i < n; i++) {
            long long value = 0;
            for (int j = i; j < n; j++) {
                value = value * 10 + (s[j] - '0');
                if (!found.count(value) && isPrime(value)) found.insert(value);
            }
        }
        vector<long long> top(found.rbegin(), found.rend());
        long long total = 0;
        for (int k = 0; k < 3 && k < (int)top.size(); k++) total += top[k];
        return total;
    }
};
