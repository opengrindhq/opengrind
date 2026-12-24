#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumUnits(vector<vector<int>>& boxTypes, int truckSize) {
        // Every box takes the same room, so the types with the most units per box go first.
        vector<vector<int>> ordered = boxTypes;
        sort(ordered.begin(), ordered.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[1] > b[1]; });
        int total = 0, loaded = 0;
        for (const auto& box : ordered) {
            int count = box[0], units = box[1];
            int room = truckSize - loaded;
            int take = min(count, room);
            int gain = take * units;
            total += gain;
            loaded += take;
            if (loaded == truckSize) {
                break;
            }
        }
        return total;
    }
};
