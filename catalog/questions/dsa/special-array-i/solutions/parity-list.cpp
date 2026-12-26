#include <vector>
using namespace std;

class Solution {
public:
    bool isArraySpecial(vector<int>& nums) {
        vector<int> parities;
        for (int value : nums) parities.push_back(value % 2);
        for (size_t i = 1; i < parities.size(); i++) {
            int prevParity = parities[i - 1];
            int curParity = parities[i];
            bool sameParity = prevParity == curParity;
            if (sameParity) return false;
        }
        return true;
    }
};
