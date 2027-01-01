#include <string>
using namespace std;

class Solution {
public:
    char dominantGrade(string grades) {
        int high = 0, low = 0;
        char bestHigh = 'Z', bestLow = 'Z', bestAll = 'Z'; // Z: none yet, it comes after every grade
        for (char g : grades) {
            if (g < bestAll) bestAll = g;
            if (g <= 'C') {
                high++;
                if (g < bestHigh) bestHigh = g;
            } else {
                low++;
                if (g < bestLow) bestLow = g;
            }
        }
        if (high > low) return bestHigh;
        if (low > high) return bestLow;
        return bestAll;
    }
};
