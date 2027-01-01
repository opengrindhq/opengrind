#include <vector>
using namespace std;

class Solution {
public:
    int numberOfPoints(vector<vector<int>>& nums) {
        vector<int> change(102, 0);
        for (auto& car : nums) {
            int start = car[0], end = car[1];
            int after = end + 1;
            change[start]++;
            change[after]--;
        }
        int carsOverPoint = 0, covered = 0;
        for (int x = 1; x <= 100; x++) {
            carsOverPoint += change[x];
            if (carsOverPoint > 0) covered++;
        }
        return covered;
    }
};
