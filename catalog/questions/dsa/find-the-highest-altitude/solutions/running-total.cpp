#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestAltitude(vector<int>& gain) {
        int altitude = 0, highest = 0;
        for (int step : gain) {
            altitude += step;
            highest = max(highest, altitude);
        }
        return highest;
    }
};
