#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    char dominantGrade(string grades) {
        int high = 0;
        char minHigh = 'Z', minLow = 'Z', minAll = 'Z';
        for (char g : grades) {
            minAll = min(minAll, g);
            if (g <= 'C') {
                high++;
                minHigh = min(minHigh, g);
            } else {
                minLow = min(minLow, g);
            }
        }
        int low = (int)grades.size() - high;
        if (high > low) return minHigh;
        if (low > high) return minLow;
        return minAll;
    }
};
