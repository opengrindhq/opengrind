#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minNumberOfHours(int initialEnergy, int initialExperience, vector<int>& energy, vector<int>& experience) {
        int totalEnergy = 0;
        for (int e : energy) totalEnergy += e;
        int energyHours = max(0, totalEnergy + 1 - initialEnergy);

        int needed = 0, gained = 0;
        for (int x : experience) {
            needed = max(needed, x - gained + 1);
            gained += x;
        }
        int experienceHours = max(0, needed - initialExperience);
        return energyHours + experienceHours;
    }
};
