#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    double minMaxRatio(vector<int>& soldiers, int tanks) {
        int n = soldiers.size();
        int spares = tanks - n;
        vector<int> sent(n, 1);                                  // tanks each battalion has
        vector<double> ratios(soldiers.begin(), soldiers.end()); // soldiers per tank in each battalion
        double worst = *max_element(ratios.begin(), ratios.end());
        for (int spare = 1; spare <= spares; spare++) {
            // Only a tank for the battalion with the largest ratio can bring the largest ratio down.
            int battalion = max_element(ratios.begin(), ratios.end()) - ratios.begin();
            sent[battalion]++;
            ratios[battalion] = (double)soldiers[battalion] / sent[battalion];
            worst = *max_element(ratios.begin(), ratios.end());
        }
        return worst;
    }
};
