#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumIndex(vector<int>& nums) {
        int n = nums.size();
        // Only one value can dominate both halves, and it must dominate the whole list, so find that value first.
        unordered_map<int, int> total;
        for (int v : nums) total[v]++;
        int x = nums[0], countX = 0;
        for (auto& [v, c] : total) {
            if (c > countX) {
                x = v;
                countX = c;
            }
        }
        int left = 0;
        for (int i = 0; i < n - 1; i++) {
            if (nums[i] == x) left++;
            int right = countX - left;
            if (2 * left > i + 1 && 2 * right > n - 1 - i) return i;
        }
        return -1;
    }
};
