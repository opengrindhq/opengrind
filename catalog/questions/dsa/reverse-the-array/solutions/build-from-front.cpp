#include <vector>
using namespace std;

class Solution {
public:
    vector<int> reverseArray(vector<int>& nums) {
        vector<int> result;
        for (int value : nums) {
            result.insert(result.begin(), value);
        }
        return result;
    }
};
