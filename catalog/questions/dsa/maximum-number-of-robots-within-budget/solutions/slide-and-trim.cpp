#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumRobots(vector<int>& chargeTimes, vector<int>& runningCosts, long long budget) {
        int n = (int)chargeTimes.size();
        // Charge times still in the window, largest first; the front is the window's largest charge.
        deque<int> charges;
        int left = 0;
        long long runningSum = 0;
        int best = 0;
        for (int right = 0; right < n; right++) {
            while (!charges.empty() && charges.back() < chargeTimes[right]) {
                charges.pop_back();
            }
            charges.push_back(chargeTimes[right]);
            runningSum += runningCosts[right];
            while (!charges.empty() && charges.front() + (long long)(right - left + 1) * runningSum > budget) {
                if (chargeTimes[left] == charges.front()) {
                    charges.pop_front();
                }
                runningSum -= runningCosts[left];
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
