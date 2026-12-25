#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> minimumAbsDifference(vector<int>& arr) {
        vector<int> values = arr;
        sort(values.begin(), values.end());
        int n = values.size();
        int best = values[1] - values[0];
        for (int i = 0; i < n - 1; i++) {
            int low = values[i];
            int high = values[i + 1];
            int gap = high - low;
            best = min(best, gap);
        }
        // A second walk, once the smallest gap is known.
        vector<vector<int>> pairs;
        for (int i = 0; i < n - 1; i++) {
            int low = values[i];
            int high = values[i + 1];
            int gap = high - low;
            if (gap == best) pairs.push_back({low, high});
        }
        return pairs;
    }
};
