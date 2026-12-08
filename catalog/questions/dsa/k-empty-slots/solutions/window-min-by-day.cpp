#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int kEmptySlots(vector<int>& bulbs, int k) {
        int n = bulbs.size();
        vector<int> day(n);
        for (int d = 1; d <= n; d++) day[bulbs[d - 1] - 1] = d;
        int best = -1;
        deque<int> window;
        for (int j = 0; j < n; j++) {
            while (!window.empty() && day[window.back()] >= day[j]) window.pop_back();
            window.push_back(j);
            while (!window.empty() && window.front() < j - k + 1) window.pop_front();
            int a = j - k, b = j + 1;
            if (a >= 0 && b < n) {
                int lo = max(day[a], day[b]);
                int inner = k > 0 ? day[window.front()] : n + 1;
                if (inner > lo && (best == -1 || lo < best)) best = lo;
            }
        }
        return best;
    }
};
