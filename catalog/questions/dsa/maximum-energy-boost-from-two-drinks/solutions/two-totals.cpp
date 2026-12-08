#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxEnergyBoost(vector<int>& energyDrinkA, vector<int>& energyDrinkB) {
        int n = energyDrinkA.size();
        vector<long long> endsA(n, 0), endsB(n, 0);
        for (int i = 0; i < n; i++) {
            long long stayA = i >= 1 ? endsA[i - 1] : 0;
            long long switchA = i >= 2 ? endsB[i - 2] : 0;
            endsA[i] = energyDrinkA[i] + max(stayA, switchA);
            long long stayB = i >= 1 ? endsB[i - 1] : 0;
            long long switchB = i >= 2 ? endsA[i - 2] : 0;
            endsB[i] = energyDrinkB[i] + max(stayB, switchB);
        }
        return max(endsA[n - 1], endsB[n - 1]);
    }
};
