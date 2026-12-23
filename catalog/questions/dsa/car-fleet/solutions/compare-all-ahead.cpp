#include <vector>
using namespace std;

class Solution {
public:
    int carFleet(int target, vector<int>& position, vector<int>& speed) {
        int n = position.size();
        int fleets = 0;
        for (int i = 0; i < n; i++) {
            long long dist = target - position[i], spd = speed[i];
            bool joins = false;
            for (int j = 0; j < n; j++) {
                long long frontDist = target - position[j], frontSpeed = speed[j];
                // Car j is in front and arrives at or after car i: car i ends up in its fleet.
                if (position[j] > position[i] && frontDist * spd >= dist * frontSpeed) {
                    joins = true;
                    break;
                }
            }
            if (!joins) fleets++;
        }
        return fleets;
    }
};
