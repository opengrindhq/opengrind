#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxYSum(vector<int>& x, vector<int>& y) {
        unordered_map<int, int> best;
        for (size_t i = 0; i < x.size(); i++) {
            auto it = best.find(x[i]);
            if (it == best.end() || y[i] > it->second) best[x[i]] = y[i];
        }
        vector<int> values;
        for (auto& kv : best) values.push_back(kv.second);
        if (values.size() < 3) return -1;
        sort(values.rbegin(), values.rend());
        return values[0] + values[1] + values[2];
    }
};
