#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> minimumAbsDifference(vector<int>& arr) {
        int n = arr.size();
        int best = abs(arr[0] - arr[1]);
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int low = min(arr[i], arr[j]);
                int high = max(arr[i], arr[j]);
                int gap = high - low;
                best = min(best, gap);
            }
        }
        vector<vector<int>> pairs;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int low = min(arr[i], arr[j]);
                int high = max(arr[i], arr[j]);
                int gap = high - low;
                if (gap == best) pairs.push_back({low, high});
            }
        }
        sort(pairs.begin(), pairs.end());
        return pairs;
    }
};
