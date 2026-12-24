#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestComponentSize(vector<int>& nums) {
        int limit = 1;
        for (int num : nums) limit = max(limit, num + 1);
        // smallest prime factor of every value up to the limit
        vector<int> smallest(limit);
        for (int i = 0; i < limit; i++) smallest[i] = i;
        for (int p = 2; p * p < limit; p++) {
            if (smallest[p] == p) {
                for (int m = p * p; m < limit; m += p) {
                    if (smallest[m] == m) smallest[m] = p;
                }
            }
        }

        vector<int> parent(limit);
        for (int i = 0; i < limit; i++) parent[i] = i;
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };

        // Join each number to each of its primes; numbers sharing a prime meet at that prime.
        for (int num : nums) {
            int x = num;
            while (x > 1) {
                int p = smallest[x];
                int rootNum = find(num), rootP = find(p);
                parent[rootNum] = rootP;
                while (x % p == 0) x /= p;
            }
        }

        vector<int> counts(limit, 0);
        int best = 1;
        for (int num : nums) {
            int root = find(num);
            best = max(best, ++counts[root]);
        }
        return best;
    }
};
