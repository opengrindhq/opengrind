#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> primeNeighbors(vector<int>& queries) {
        int limit = *max_element(queries.begin(), queries.end()) + 2;
        vector<bool> isPrime(limit, true);
        isPrime[0] = isPrime[1] = false;
        for (int i = 2; (long long)i * i < limit; i++) {
            if (isPrime[i]) {
                for (int j = i * i; j < limit; j += i) isPrime[j] = false;
            }
        }
        vector<bool> out;
        for (int n : queries) out.push_back(isPrime[n - 1] && isPrime[n + 1]);
        return out;
    }
};
