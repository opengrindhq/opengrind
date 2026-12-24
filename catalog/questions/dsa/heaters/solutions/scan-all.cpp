#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int findRadius(vector<int>& houses, vector<int>& heaters) {
        int radius = 0;
        for (int house : houses) {
            int nearest = INT_MAX;
            for (int heater : heaters) {
                int distance = abs(house - heater);
                nearest = min(nearest, distance);
            }
            radius = max(radius, nearest);
        }
        return radius;
    }
};
