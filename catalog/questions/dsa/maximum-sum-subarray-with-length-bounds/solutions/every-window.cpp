#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumWithLengthBounds(vector<int>& profit, int low, int high) {
        int n = profit.size();
        int best = INT_MIN;
        for (int start = 0; start < n; start++) {
            for (int length = low; length <= high; length++) {
                if (start + length > n) break;
                int total = 0;
                for (int day = start; day < start + length; day++) total += profit[day];
                best = max(best, total);
            }
        }
        return best;
    }
};
