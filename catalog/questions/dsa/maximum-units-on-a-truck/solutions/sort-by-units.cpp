#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumUnits(vector<vector<int>>& boxTypes, int truckSize) {
        // Every box takes the same room, so the types with the most units per box go first.
        sort(boxTypes.begin(), boxTypes.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[1] > b[1]; });
        int total = 0, room = truckSize;
        for (const auto& box : boxTypes) {
            int take = min(box[0], room);
            total += take * box[1];
            room -= take;
            if (room == 0) {
                break;
            }
        }
        return total;
    }
};
