#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRemovals(vector<int>& arr, int k) {
        vector<int> values(arr);
        sort(values.begin(), values.end());
        int n = (int)values.size();
        int best = 0;
        int right = 0;
        for (int left = 0; left < n; left++) {
            while (right < n && (long long)values[right] - values[left] <= k) {
                right++;
            }
            best = max(best, right - left);
        }
        return n - best;
    }
};
