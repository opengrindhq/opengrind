#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kIncreasing(vector<int>& arr, int k) {
        int n = arr.size();
        vector<int> best(n, 0);  // best[i]: the most values kept in i's chain, when arr[i] is the last one kept
        int kept = 0;
        for (int start = 0; start < k; ++start) {
            int longest = 0;
            for (int i = start; i < n; i += k) {
                int before = 0;
                for (int j = start; j < i; j += k) {
                    if (arr[j] <= arr[i]) before = max(before, best[j]);
                }
                best[i] = before + 1;
                longest = max(longest, before + 1);
            }
            kept += longest;
        }
        return n - kept;
    }
};
