#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countVehicles(int vehicles, int wheels) {
        int four = (wheels - 2 * vehicles) / 2;
        return {vehicles - four, four};
    }
};
