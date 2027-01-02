#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxPrefixMexSum(vector<int>& arr) {
        vector<int> order = arr;
        sort(order.begin(), order.end());
        long long best = 0;
        do {
            unordered_set<int> seen;
            int mex = 0;
            long long total = 0;
            for (int value : order) {
                seen.insert(value);
                while (seen.count(mex)) mex++;
                total += mex;
            }
            best = max(best, total);
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
