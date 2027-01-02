#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxEnergyBoost(vector<int>& energyDrinkA, vector<int>& energyDrinkB) {
        int last = (int)energyDrinkA.size() - 1;
        long long endsA = bestEnding(energyDrinkA, energyDrinkB, 'A', last);
        long long endsB = bestEnding(energyDrinkA, energyDrinkB, 'B', last);
        return max(endsA, endsB);
    }

private:
    // The most energy from hour 0 to this hour, when this hour's drink is `drink`.
    long long bestEnding(vector<int>& energyDrinkA, vector<int>& energyDrinkB, char drink, int hour) {
        long long boost = drink == 'A' ? energyDrinkA[hour] : energyDrinkB[hour];
        char other = drink == 'A' ? 'B' : 'A';
        long long best = boost;
        for (int back = 1; back <= 2; back++) {
            // One hour back we drank the same drink. Two hours back it was the other one.
            char pick = back == 1 ? drink : other;
            int then = hour - back;
            if (then >= 0) {
                long long past = bestEnding(energyDrinkA, energyDrinkB, pick, then);
                long long total = boost + past;
                best = max(best, total);
            }
        }
        return best;
    }
};
