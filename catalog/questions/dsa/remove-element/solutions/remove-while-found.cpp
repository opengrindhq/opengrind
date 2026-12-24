#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> removeElement(vector<int>& nums, int val) {
        vector<int> result = nums;
        while (find(result.begin(), result.end(), val) != result.end()) {
            int place = (int)(find(result.begin(), result.end(), val) - result.begin());
            result.erase(result.begin() + place); // every number after it moves one place left
        }
        return result;
    }
};
