#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumSmallerEarlier(vector<int>& resistance) {
        const long long MOD = 1'000'000'007LL;
        vector<int> values(resistance);
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        int size = values.size();
        vector<long long> tree(size + 1, 0);  // tree[i]: the sum stored in block i; block 0 is not used
        vector<int> result;
        result.reserve(resistance.size());
        for (int x : resistance) {
            int rank = lower_bound(values.begin(), values.end(), x) - values.begin() + 1;
            long long total = 0;
            for (int i = rank - 1; i > 0; i -= i & -i) total += tree[i];
            result.push_back((int)(total % MOD));
            for (int i = rank; i <= size; i += i & -i) tree[i] = (tree[i] + x) % MOD;
        }
        return result;
    }
};
