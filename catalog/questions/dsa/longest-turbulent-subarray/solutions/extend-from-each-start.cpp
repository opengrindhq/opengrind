#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTurbulenceSize(vector<int>& arr) {
        int n = (int)arr.size();
        int best = 1;
        for (int start = 0; start < n; start++) {
            int length = 1;
            for (int k = start; k < n - 1; k++) {
                int before = arr[k], now = arr[k + 1];
                if (before == now) break;
                bool rising = before < now;
                // Two steps in the same direction in a row end the run.
                if (k > start && rising == (arr[k - 1] < before)) break;
                length++;
            }
            best = max(best, length);
        }
        return best;
    }
};
