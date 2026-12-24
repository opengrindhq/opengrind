#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumUnits(vector<vector<int>>& boxTypes, int truckSize) {
        vector<int> unused(boxTypes.size());
        iota(unused.begin(), unused.end(), 0);
        int total = 0, loaded = 0;
        while (!unused.empty() && loaded < truckSize) {
            auto at = max_element(unused.begin(), unused.end(),
                                  [&](int a, int b) { return boxTypes[a][1] < boxTypes[b][1]; });
            int best = *at;
            unused.erase(at);
            int count = boxTypes[best][0], units = boxTypes[best][1];
            int room = truckSize - loaded;
            int take = min(count, room);
            int gain = take * units;
            total += gain;
            loaded += take;
        }
        return total;
    }
};
