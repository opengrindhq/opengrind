#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findUnpaired(vector<int>& nums, int k) {
        unordered_set<int> present(nums.begin(), nums.end());
        for (int x : nums) {
            if (!present.count(x ^ k)) return x;
        }
        return -1;
    }
};
