#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findSubarray(vector<int>& arr) {
        int n = arr.size();
        int lo = 0, hi = 0;
        for (int j = 1; j < n; j++) {
            if (arr[j] - j - (arr[lo] - lo) >= 2) return {lo + 1, j + 1};
            if (arr[hi] + hi - (arr[j] + j) >= 2) return {hi + 1, j + 1};
            if (arr[j] - j < arr[lo] - lo) lo = j;
            if (arr[j] + j > arr[hi] + hi) hi = j;
        }
        return {-1, -1};
    }
};
