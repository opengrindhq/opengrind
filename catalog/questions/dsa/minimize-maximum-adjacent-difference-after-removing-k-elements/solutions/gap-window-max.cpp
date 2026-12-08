#include <climits>
#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxGap(vector<int>& values, int k) {
        int n = values.size();
        int width = n - k - 1;
        vector<int> gaps(n - 1);
        for (int i = 0; i + 1 < n; i++) gaps[i] = values[i + 1] - values[i];
        deque<int> dq;
        int best = INT_MAX;
        for (int i = 0; i < n - 1; i++) {
            while (!dq.empty() && gaps[dq.back()] <= gaps[i]) dq.pop_back();
            dq.push_back(i);
            if (dq.front() <= i - width) dq.pop_front();
            if (i >= width - 1) best = min(best, gaps[dq.front()]);
        }
        return best;
    }
};
