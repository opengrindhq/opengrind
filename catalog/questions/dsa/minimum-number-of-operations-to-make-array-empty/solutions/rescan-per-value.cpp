#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        unordered_set<int> values(nums.begin(), nums.end());
        int total = 0;
        for (int value : values) {
            int count = 0;
            for (int other : nums) {
                if (other == value) count++;
            }
            if (count == 1) return -1;
            int moves = (count + 2) / 3;
            total += moves;
        }
        return total;
    }
};
