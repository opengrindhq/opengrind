#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countVehicles(int vehicles, int wheels) {
        int extra = wheels - 2 * vehicles;
        int four = extra / 2;
        int two = vehicles - four;
        return {two, four};
    }
};
