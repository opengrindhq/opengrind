#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumSmallerEarlier(vector<int>& resistance) {
        const long long MOD = 1000000007LL;
        vector<int> values(resistance);
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        int m = values.size();
        vector<long long> tree(m + 1, 0);
        vector<int> result;
        result.reserve(resistance.size());
        for (int x : resistance) {
            int r = lower_bound(values.begin(), values.end(), x) - values.begin() + 1;
            long long total = 0;
            for (int i = r - 1; i > 0; i -= i & -i) total += tree[i];
            result.push_back((int)(total % MOD));
            for (int i = r; i <= m; i += i & -i) tree[i] = (tree[i] + x) % MOD;
        }
        return result;
    }
};
