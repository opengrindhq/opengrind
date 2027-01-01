#include <vector>
using namespace std;

class Solution {
public:
    int countTestedDevices(vector<int>& batteryPercentages) {
        int n = batteryPercentages.size();
        int testsRun = 0;
        for (int device = 0; device < n; device++) {
            // Each earlier test took one percent, until the battery was empty.
            int remaining = batteryPercentages[device] - testsRun;
            if (remaining > 0) {
                testsRun++;
            }
        }
        return testsRun;
    }
};
