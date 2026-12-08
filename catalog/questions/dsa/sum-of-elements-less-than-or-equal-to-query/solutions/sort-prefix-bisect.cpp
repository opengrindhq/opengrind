#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> sumAtMost(vector<int>& arr, vector<int>& queries) {
        vector<int> values(arr);
        sort(values.begin(), values.end());
        vector<long long> prefix(values.size() + 1, 0);
        for (size_t i = 0; i < values.size(); i++) {
            prefix[i + 1] = prefix[i] + values[i];
        }
        vector<long long> out;
        for (int q : queries) {
            int k = upper_bound(values.begin(), values.end(), q) - values.begin();
            out.push_back(prefix[k]);
        }
        return out;
    }
};
