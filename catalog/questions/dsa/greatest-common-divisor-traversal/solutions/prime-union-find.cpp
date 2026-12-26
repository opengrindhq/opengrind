#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool canTraverseAllPairs(vector<int>& nums) {
        if (nums.size() == 1) return true;
        for (int v : nums) {
            if (v == 1) return false;
        }
        int top = *max_element(nums.begin(), nums.end());
        // The smallest prime of every number up to the largest value.
        vector<int> smallest(top + 1);
        for (int i = 0; i <= top; i++) smallest[i] = i;
        for (int p = 2; p * p <= top; p++) {
            if (smallest[p] == p) {
                for (int m = p * p; m <= top; m += p) {
                    if (smallest[m] == m) smallest[m] = p;
                }
            }
        }

        vector<int> parent(top + 1);
        for (int i = 0; i <= top; i++) parent[i] = i;
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };

        // Join each value to each of its primes. Values that share a prime meet there, in one group.
        for (int v : nums) {
            int x = v;
            while (x > 1) {
                int p = smallest[x];
                int rootV = find(v), rootP = find(p);
                parent[rootV] = rootP;
                while (x % p == 0) x /= p;
            }
        }

        int root = find(nums[0]);
        for (int v : nums) {
            if (find(v) != root) return false;
        }
        return true;
    }
};
