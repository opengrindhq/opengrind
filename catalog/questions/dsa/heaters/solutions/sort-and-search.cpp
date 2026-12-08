#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findRadius(vector<int>& houses, vector<int>& heaters) {
        vector<int> sorted = heaters;
        sort(sorted.begin(), sorted.end());
        int radius = 0;
        for (int house : houses) {
            auto it = lower_bound(sorted.begin(), sorted.end(), house);
            int nearest = INT_MAX;
            if (it != sorted.end()) nearest = *it - house;
            if (it != sorted.begin()) nearest = min(nearest, house - *(it - 1));
            radius = max(radius, nearest);
        }
        return radius;
    }
};
