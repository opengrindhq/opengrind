#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxYSum(vector<int>& x, vector<int>& y) {
        unordered_map<int, int> best;  // x-value -> largest y seen with it
        for (size_t i = 0; i < x.size(); i++) {
            int key = x[i], value = y[i];
            auto old = best.find(key);
            if (old == best.end() || value > old->second) best[key] = value;
        }

        if (best.size() < 3) return -1;
        vector<int> values;
        for (auto& entry : best) values.push_back(entry.second);
        sort(values.rbegin(), values.rend());
        int total = 0;
        for (int rank = 0; rank < 3; rank++) total += values[rank];
        return total;
    }
};
