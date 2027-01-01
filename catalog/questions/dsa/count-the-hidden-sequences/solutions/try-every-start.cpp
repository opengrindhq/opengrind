#include <vector>
using namespace std;

class Solution {
public:
    int numberOfArrays(vector<int>& differences, int lower, int upper) {
        int ways = 0;
        for (int first = lower; first <= upper; first++) {
            int value = first;
            bool fits = true;
            for (int step : differences) {
                value += step;
                if (value < lower || value > upper) {
                    fits = false;
                    break;
                }
            }
            if (fits) ways++;
        }
        return ways;
    }
};
