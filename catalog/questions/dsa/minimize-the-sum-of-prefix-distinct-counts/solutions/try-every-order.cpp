#include <algorithm>
#include <climits>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long minPrefixDistinctSum(vector<int>& nums) {
        vector<int> order(nums);
        sort(order.begin(), order.end());
        long long best = LLONG_MAX;
        do {
            unordered_set<int> seen;
            long long total = 0;
            for (int x : order) {
                seen.insert(x);
                total += seen.size();
            }
            best = min(best, total);
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
