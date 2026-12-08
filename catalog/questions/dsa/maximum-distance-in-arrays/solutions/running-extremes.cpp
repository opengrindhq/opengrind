#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<vector<int>>& arrays) {
        int best = 0;
        int low = arrays[0][0];
        int high = arrays[0].back();
        for (size_t i = 1; i < arrays.size(); i++) {
            const vector<int>& arr = arrays[i];
            best = max(best, max(arr.back() - low, high - arr[0]));
            low = min(low, arr[0]);
            high = max(high, arr.back());
        }
        return best;
    }
};
