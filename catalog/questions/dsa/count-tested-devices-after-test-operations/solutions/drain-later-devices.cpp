#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countTestedDevices(vector<int>& batteryPercentages) {
        vector<int> left = batteryPercentages;
        int n = left.size();
        int tested = 0;
        for (int device = 0; device < n; device++) {
            if (left[device] > 0) {
                tested++;
                // The test drains every later device, and none goes below zero.
                for (int later = device + 1; later < n; later++) {
                    left[later] = max(0, left[later] - 1);
                }
            }
        }
        return tested;
    }
};
