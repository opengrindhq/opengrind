#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findExtrema(vector<int>& arr) {
        int n = arr.size();
        vector<int> minima, maxima;
        for (int i = 0; i < n; i++) {
            bool lower = true, higher = true;
            for (int j : {i - 1, i + 1}) {
                if (j < 0 || j >= n) continue;
                if (arr[i] >= arr[j]) lower = false;
                if (arr[i] <= arr[j]) higher = false;
            }
            if (lower) minima.push_back(i);
            if (higher) maxima.push_back(i);
        }
        if (minima.empty()) minima.push_back(-1);
        if (maxima.empty()) maxima.push_back(-1);
        return {minima, maxima};
    }
};
