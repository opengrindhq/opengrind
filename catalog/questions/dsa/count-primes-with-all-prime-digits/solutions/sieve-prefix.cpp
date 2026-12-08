#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countMegaprimes(vector<vector<int>>& queries) {
        const int limit = 8000;
        vector<bool> isPrime(limit + 1, true);
        isPrime[0] = false;
        isPrime[1] = false;
        for (int p = 2; p * p <= limit; p++) {
            if (isPrime[p]) {
                for (int m = p * p; m <= limit; m += p) isPrime[m] = false;
            }
        }
        vector<int> prefix(limit + 1, 0);
        for (int n = 1; n <= limit; n++) {
            bool good = isPrime[n];
            for (int x = n; x > 0 && good; x /= 10) {
                int d = x % 10;
                if (d != 2 && d != 3 && d != 5 && d != 7) good = false;
            }
            prefix[n] = prefix[n - 1] + (good ? 1 : 0);
        }
        vector<int> answer;
        for (auto &q : queries) answer.push_back(prefix[q[1]] - prefix[q[0] - 1]);
        return answer;
    }
};
