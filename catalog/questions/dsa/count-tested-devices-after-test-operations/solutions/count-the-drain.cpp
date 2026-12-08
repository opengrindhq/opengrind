#include <vector>
using namespace std;

class Solution {
public:
    int countTestedDevices(vector<int>& batteryPercentages) {
        int testsRun = 0;
        for (int battery : batteryPercentages) {
            // Every earlier test lowered this device by one.
            if (battery - testsRun > 0) {
                testsRun++;
            }
        }
        return testsRun;
    }
};
