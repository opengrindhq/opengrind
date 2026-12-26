#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumIndex(vector<int>& nums) {
        int n = nums.size();
        // Only one value can dominate both parts: the one that dominates the whole list. So find it first.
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
            int leftSize = i + 1;
            int rightSize = n - leftSize;
            bool leftOk = 2 * left > leftSize;
            bool rightOk = 2 * right > rightSize;
            if (leftOk && rightOk) return i;
        }
        return -1;
    }
};
