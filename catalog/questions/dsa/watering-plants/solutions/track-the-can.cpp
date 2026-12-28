#include <vector>
using namespace std;

class Solution {
public:
    int wateringPlants(vector<int>& plants, int capacity) {
        int water = capacity;
        int steps = (int)plants.size();
        for (int i = 0; i < (int)plants.size(); i++) {
            if (water < plants[i]) {
                // i steps back to the river, and i more to be where we were.
                int extra = 2 * i;
                steps += extra;
                water = capacity;
            }
            water -= plants[i];
        }
        return steps;
    }
};
