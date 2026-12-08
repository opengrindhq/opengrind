#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int furthestBuilding(vector<int>& heights, int bricks, int ladders) {
        // Min-heap of the climbs currently covered by ladders.
        priority_queue<int, vector<int>, greater<int>> covered;
        for (int i = 0; i + 1 < (int)heights.size(); i++) {
            int climb = heights[i + 1] - heights[i];
            if (climb <= 0) continue;
            covered.push(climb);
            if ((int)covered.size() > ladders) {
                bricks -= covered.top();
                covered.pop();
                if (bricks < 0) return i;
            }
        }
        return (int)heights.size() - 1;
    }
};
