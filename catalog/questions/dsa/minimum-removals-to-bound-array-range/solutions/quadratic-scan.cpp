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
        for (int left = 0; left < n; left++) {
            for (int right = left; right < n; right++) {
                // How far the value at right is above the start.
                long long above = (long long)values[right] - values[left];
                if (above > k) {
                    break;
                }
                int kept = right - left + 1;
                best = max(best, kept);
            }
        }
        return n - best;
    }
};
