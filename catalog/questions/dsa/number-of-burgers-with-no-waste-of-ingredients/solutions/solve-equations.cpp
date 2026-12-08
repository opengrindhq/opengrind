#include <vector>
using namespace std;

class Solution {
public:
    vector<int> numOfBurgers(int tomatoSlices, int cheeseSlices) {
        int t = tomatoSlices, c = cheeseSlices;
        if (t % 2 != 0 || t < 2 * c || t > 4 * c) return {};
        int jumbo = (t - 2 * c) / 2;
        return {jumbo, c - jumbo};
    }
};
