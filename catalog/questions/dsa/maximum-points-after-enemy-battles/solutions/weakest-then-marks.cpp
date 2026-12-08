#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumPoints(vector<int>& enemyEnergies, int currentEnergy) {
        long long weakest = *min_element(enemyEnergies.begin(), enemyEnergies.end());
        if (currentEnergy < weakest) return 0;
        long long total = 0;
        for (int energy : enemyEnergies) total += energy;
        // The first attack on the weakest enemy is paid for once; all the energy after that buys more attacks on it.
        return (currentEnergy + total) / weakest - 1;
    }
};
