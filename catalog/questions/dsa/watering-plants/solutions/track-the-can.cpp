#include <vector>
using namespace std;

class Solution {
public:
    int wateringPlants(vector<int>& plants, int capacity) {
        int water = capacity;
        int steps = (int)plants.size();
        for (int i = 0; i < (int)plants.size(); i++) {
            if (water < plants[i]) {
                // Walk back to the river and out to this plant again.
                steps += 2 * i;
                water = capacity;
            }
            water -= plants[i];
        }
        return steps;
    }
};
