#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int thirdMax(vector<int>& nums) {
        vector<int> distinct(nums);
        sort(distinct.begin(), distinct.end(), greater<int>());
        distinct.erase(unique(distinct.begin(), distinct.end()), distinct.end());
        if (distinct.size() >= 3) return distinct[2];
        return distinct[0];
    }
};
