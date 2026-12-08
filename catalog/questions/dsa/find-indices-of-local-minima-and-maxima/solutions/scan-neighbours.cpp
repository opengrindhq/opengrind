#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findExtrema(vector<int>& arr) {
        int n = arr.size();
        vector<int> minima, maxima;
        for (int i = 0; i < n; i++) {
            bool lowerThanAll = true, higherThanAll = true;
            for (int j : {i - 1, i + 1}) {
                if (j < 0 || j >= n) continue;
                if (arr[i] >= arr[j]) lowerThanAll = false;
                if (arr[i] <= arr[j]) higherThanAll = false;
            }
            if (lowerThanAll) minima.push_back(i);
            if (higherThanAll) maxima.push_back(i);
        }
        if (minima.empty()) minima.push_back(-1);
        if (maxima.empty()) maxima.push_back(-1);
        return {minima, maxima};
    }
};
