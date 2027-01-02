#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxEnergyBoost(vector<int>& energyDrinkA, vector<int>& energyDrinkB) {
        int last = (int)energyDrinkA.size() - 1;
        return max(bestEnding(energyDrinkA, energyDrinkB, 'A', last),
                   bestEnding(energyDrinkA, energyDrinkB, 'B', last));
    }

private:
    // The most energy from hour 0 to this hour, when this hour's drink is `drink`.
    long long bestEnding(vector<int>& energyDrinkA, vector<int>& energyDrinkB, char drink, int hour) {
        long long boost = drink == 'A' ? energyDrinkA[hour] : energyDrinkB[hour];
        char other = drink == 'A' ? 'B' : 'A';
        long long before = 0;
        for (int back = 1; back <= 2; back++) {
            // One hour back we drank the same drink. Two hours back it was the other one.
            char earlier = back == 1 ? drink : other;
            if (hour >= back) {
                before = max(before, bestEnding(energyDrinkA, energyDrinkB, earlier, hour - back));
            }
        }
        long long total = boost + before;
        return total;
    }
};
