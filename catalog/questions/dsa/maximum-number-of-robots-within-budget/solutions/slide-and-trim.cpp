#include <algorithm>
#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumRobots(vector<int>& chargeTimes, vector<int>& runningCosts, long long budget) {
        int n = (int)chargeTimes.size();
        // Charges that can still be the window's largest, largest first. Equal charges all stay.
        deque<int> charges;
        int left = 0;
        long long runningSum = 0;
        int best = 0;
        for (int right = 0; right < n; right++) {
            int charge = chargeTimes[right];
            while (!charges.empty() && charges.back() < charge) {
                charges.pop_back();  // smaller than charge, and its robot leaves sooner
            }
            charges.push_back(charge);
            runningSum += runningCosts[right];
            int length = right - left + 1;
            int top = charges.front();
            long long cost = top + length * runningSum;
            while (cost > budget) {
                if (chargeTimes[left] == top) {
                    charges.pop_front();  // the largest charge leaves with its robot
                }
                runningSum -= runningCosts[left];
                left++;
                length--;
                top = charges.empty() ? 0 : charges.front();  // an empty window costs nothing
                cost = top + length * runningSum;
            }
            best = max(best, length);
        }
        return best;
    }
};
