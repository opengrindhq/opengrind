#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(string colors, vector<int>& neededTime) {
        int n = (int)colors.size();
        int total = 0;
        int i = 0;  // where the current run starts
        while (i < n) {
            char color = colors[i];
            int keep = i;  // the costliest balloon of this run so far
            int runSum = 0;
            int j = i;
            while (j < n && colors[j] == color) {
                runSum += neededTime[j];
                if (neededTime[j] > neededTime[keep]) keep = j;
                j++;
            }
            // One balloon of the run stays. All the others come off.
            int runMax = neededTime[keep];
            int runCost = runSum - runMax;
            total += runCost;
            i = j;
        }
        return total;
    }
};
