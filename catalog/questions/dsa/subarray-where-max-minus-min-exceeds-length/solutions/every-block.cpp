#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findSubarray(vector<int>& arr) {
        int n = arr.size();
        for (int l = 0; l < n; l++) {
            int mx = arr[l], mn = arr[l];
            for (int r = l; r < n; r++) {
                mx = max(mx, arr[r]);
                mn = min(mn, arr[r]);
                int gap = mx - mn;
                int length = r - l + 1;
                if (gap > length) return {l + 1, r + 1};
            }
        }
        return {-1, -1};
    }
};
