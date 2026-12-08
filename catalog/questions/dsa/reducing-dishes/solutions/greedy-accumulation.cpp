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
            if (running_sum + score <= 0) {
                break;
            }
            running_sum += score;
            total += running_sum;
        }
        return total;
    }
};
