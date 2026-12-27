#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int kEmptySlots(vector<int>& bulbs, int k) {
        int n = bulbs.size();
        vector<int> day(n + 1);  // day[p]: the day lamp p lights; place 0 is unused
        for (int d = 1; d <= n; d++) day[bulbs[d - 1]] = d;
        int best = -1;
        deque<int> waiting;  // lamps between the ends, their days rising from front to back
        for (int lamp = 1; lamp < n; lamp++) {  // the last one between; the right end is next to it
            int left = lamp - k, right = lamp + 1;
            while (!waiting.empty() && day[waiting.back()] > day[lamp]) waiting.pop_back();
            waiting.push_back(lamp);
            while (!waiting.empty() && waiting.front() <= left) waiting.pop_front();
            if (left >= 1) {
                int earliest = k > 0 ? day[waiting.front()] : n + 1;
                int later = max(day[left], day[right]);
                if (earliest > later && (best == -1 || later < best)) best = later;
            }
        }
        return best;
    }
};
