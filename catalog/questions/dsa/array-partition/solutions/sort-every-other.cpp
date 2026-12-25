#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int arrayPairSum(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int total = 0;
        for (size_t i = 0; i < ordered.size(); i += 2) {
            int smaller = ordered[i];
            total += smaller;
        }
        return total;
    }
};
