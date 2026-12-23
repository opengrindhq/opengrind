#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maxSatisfaction(vector<int>& satisfaction) {
        sort(satisfaction.rbegin(), satisfaction.rend());
        int running_sum = 0;
        int total = 0;
        for (int score : satisfaction) {
            // What the total gains if this dish is served before all the chosen ones.
            int new_sum = running_sum + score;
            if (new_sum <= 0) {
                break;
            }
            running_sum = new_sum;
            total += running_sum;
        }
        return total;
    }
};
