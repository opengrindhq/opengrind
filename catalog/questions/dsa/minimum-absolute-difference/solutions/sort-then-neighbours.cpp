#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> minimumAbsDifference(vector<int>& arr) {
        vector<int> values = arr;
        sort(values.begin(), values.end());
        int best = values[1] - values[0];
        for (size_t i = 1; i + 1 < values.size(); i++) {
            best = min(best, values[i + 1] - values[i]);
        }
        vector<vector<int>> result;
        for (size_t i = 0; i + 1 < values.size(); i++) {
            if (values[i + 1] - values[i] == best) result.push_back({values[i], values[i + 1]});
        }
        return result;
    }
};
