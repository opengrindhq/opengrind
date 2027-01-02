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
                // A multiple between i and i * i has a smaller prime factor, so it is already struck out.
                int square = i * i;
                for (int j = square; j < limit; j += i) isPrime[j] = false;
            }
        }
        vector<bool> out;
        for (int n : queries) {
            int below = n - 1, above = n + 1;
            out.push_back(isPrime[below] && isPrime[above]);
        }
        return out;
    }
};
