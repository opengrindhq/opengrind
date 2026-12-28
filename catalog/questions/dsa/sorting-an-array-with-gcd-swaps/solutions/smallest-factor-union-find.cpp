#include <algorithm>
#include <functional>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    bool canSortWithGcdSwaps(vector<int>& nums) {
        int limit = *max_element(nums.begin(), nums.end()) + 1;
        // Smallest prime factor of every number up to the largest value.
        vector<int> spf(limit);
        iota(spf.begin(), spf.end(), 0);
        for (long long i = 2; i * i < limit; i++) {
            if (spf[i] == i) {
                for (long long j = i * i; j < limit; j += i) {
                    if (spf[j] == j) spf[j] = (int)i;
                }
            }
        }
        vector<int> parent(limit);
        iota(parent.begin(), parent.end(), 0);
        function<int(int)> find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        // Join each value's prime factors into one set. Values that share a factor then share a set.
        for (int v : nums) {
            int first = spf[v];
            int x = v;
            while (x > 1) {
                int p = spf[x];
                int rootP = find(p), rootFirst = find(first);
                parent[rootP] = rootFirst;
                while (x % p == 0) x /= p;
            }
        }
        // Each position can be filled only by a value from its own set.
        vector<int> order = nums;
        sort(order.begin(), order.end());
        for (size_t i = 0; i < nums.size(); i++) {
            int original = nums[i], target = order[i];
            int groupNow = find(spf[original]), groupGoal = find(spf[target]);
            if (original != target && groupNow != groupGoal) return false;
        }
        return true;
    }
};
