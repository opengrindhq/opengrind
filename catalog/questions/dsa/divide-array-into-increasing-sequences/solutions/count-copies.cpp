#include <algorithm>
#include <unordered_map>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string divideIntoIncreasing(vector<int>& nums, int k) {
        unordered_map<int, int> counts;
        int most = 0;
        for (int x : nums) {
            most = max(most, ++counts[x]);
        }
        return (long long)most * k <= (long long)nums.size() ? "YES" : "NO";
    }
};
