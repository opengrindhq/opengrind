#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(string colors, vector<int>& neededTime) {
        int n = colors.size();
        int total = 0;
        int i = 0;
        while (i < n) {
            int j = i, sum = 0, best = 0;
            while (j < n && colors[j] == colors[i]) {
                sum += neededTime[j];
                best = max(best, neededTime[j]);
                j++;
            }
            total += sum - best;
            i = j;
        }
        return total;
    }
};
