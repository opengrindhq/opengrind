#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPrime(long long value) {
        if (value < 2) return false;
        for (long long d = 2; d * d <= value; d++) {
            if (value % d == 0) return false;
        }
        return true;
    }

    long long sumLargestPrimes(string s) {
        set<long long> found;
        int n = s.size();
        for (int start = 0; start < n; start++) {
            long long value = 0;
            for (int end = start; end < n; end++) {
                int digit = s[end] - '0';
                value = value * 10 + digit;
                if (!found.count(value) && isPrime(value)) found.insert(value);
            }
        }
        vector<long long> top(found.rbegin(), found.rend());
        long long total = 0;
        for (int k = 0; k < 3 && k < (int)top.size(); k++) total += top[k];
        return total;
    }
};
