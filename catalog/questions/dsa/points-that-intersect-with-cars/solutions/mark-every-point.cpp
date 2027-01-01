#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfPoints(vector<vector<int>>& nums) {
        unordered_set<int> covered;
        for (auto& car : nums) {
            int start = car[0], end = car[1];
            for (int x = start; x <= end; x++) {
                covered.insert(x);
            }
        }
        return covered.size();
    }
};
