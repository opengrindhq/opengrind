#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumWithLengthBounds(vector<int>& profit, int low, int high) {
        int n = profit.size();
        vector<int> prefix(n + 1, 0);
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + profit[k];
        vector<int> dq(n + 1, 0);
        int head = 0, tail = 0;
        int best = INT_MIN;
        for (int j = low; j <= n; j++) {
            int i = j - low;
            while (tail > head && prefix[dq[tail - 1]] >= prefix[i]) tail--;
            dq[tail++] = i;
            while (dq[head] < j - high) head++;
            best = max(best, prefix[j] - prefix[dq[head]]);
        }
        return best;
    }
};
