#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int findMaxValueOfEquation(vector<vector<int>>& points, int k) {
        int best = 0;
        bool found = false;
        vector<int> early;  // early[i] = y - x: what point i adds as the earlier point of a pair
        deque<int> window;  // indices of points still worth pairing with, early scores falling from front to back
        for (int j = 0; j < (int)points.size(); j++) {
            int xj = points[j][0], yj = points[j][1];
            early.push_back(yj - xj);
            int late = yj + xj;  // what point j adds as the later point of a pair
            // x only grows, so a front that is too far away is out of reach for good.
            while (!window.empty() && xj - points[window.front()][0] > k) window.pop_front();
            if (!window.empty()) {
                int i = window.front();
                int value = early[i] + late;
                if (!found || value > best) best = value;
                found = true;
            }
            // A point that scores no more than point j goes out of reach sooner, so it is never needed again.
            while (!window.empty() && early[window.back()] <= early[j]) window.pop_back();
            window.push_back(j);
        }
        return best;
    }
};
