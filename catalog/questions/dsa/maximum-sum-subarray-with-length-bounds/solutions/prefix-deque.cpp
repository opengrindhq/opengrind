#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumWithLengthBounds(vector<int>& profit, int low, int high) {
        int n = profit.size();
        vector<int> prefix(n + 1, 0);  // prefix[k]: the total of the first k days
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + profit[k];
        vector<int> dq(n + 1, 0);  // the queue of starts is dq[head..tail - 1]
        int head = 0, tail = 0;
        int best = INT_MIN;
        for (int j = low; j <= n; j++) {
            int i = j - low;
            while (tail > head && prefix[dq[tail - 1]] >= prefix[i]) tail--;  // beaten: start i is newer, and its total is no bigger
            dq[tail++] = i;
            int oldest = j - high;
            while (dq[head] < oldest) head++;  // its run would be too long from now on
            int front = dq[head];
            int length = j - front;  // the run's length, always from low to high
            int total = prefix[j] - prefix[front];
            best = max(best, total);
        }
        return best;
    }
};
