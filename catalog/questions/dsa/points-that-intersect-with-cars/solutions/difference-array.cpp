#include <vector>
using namespace std;

class Solution {
public:
    int numberOfPoints(vector<vector<int>>& nums) {
        vector<int> change(102, 0);
        for (auto& car : nums) {
            change[car[0]]++;
            change[car[1] + 1]--;
        }
        int covered = 0, carsOverPoint = 0;
        for (int x = 1; x <= 100; x++) {
            carsOverPoint += change[x];
            if (carsOverPoint > 0) covered++;
        }
        return covered;
    }
};
