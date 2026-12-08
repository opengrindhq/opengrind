#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctReport(vector<int>& nums) {
        unordered_set<int> seen(nums.begin(), nums.end());
        vector<int> distinct(seen.begin(), seen.end());
        sort(distinct.begin(), distinct.end());
        int count = distinct.size();
        distinct.insert(distinct.begin(), count);
        return distinct;
    }
};
