#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countVehicles(int vehicles, int wheels) {
        // Every try splits the same number of vehicles, with one more four-wheeler each time.
        for (int four = 0; four <= vehicles; four++) {
            int two = vehicles - four;
            int counted = 2 * two + 4 * four;
            if (counted == wheels) return {two, four};
        }
        return {};
    }
};
