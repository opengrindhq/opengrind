#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minNumberOfHours(int initialEnergy, int initialExperience, vector<int>& energy, vector<int>& experience) {
        int totalCost = 0;
        for (int cost : energy) {
            totalCost += cost;
        }
        int energyNeeded = totalCost + 1;
        int energyHours = max(0, energyNeeded - initialEnergy);

        int needed = 0;
        int gained = 0;
        for (int x : experience) {
            int startNeeded = x + 1 - gained;
            needed = max(needed, startNeeded);
            gained += x;
        }
        int experienceHours = max(0, needed - initialExperience);
        return energyHours + experienceHours;
    }
};
