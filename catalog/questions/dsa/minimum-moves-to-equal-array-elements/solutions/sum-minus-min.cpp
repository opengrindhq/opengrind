#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(vector<int>& nums) {
        long long total = 0;
        for (int x : nums) total += x;
        long long lowest = *min_element(nums.begin(), nums.end());
        return (int)(total - (long long)nums.size() * lowest);
    }
};
