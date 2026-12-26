#include <vector>
using namespace std;

class Solution {
public:
    bool validPartition(vector<int>& nums) {
        int n = nums.size();
        // Start positions still to try. Every choice is explored; nothing is remembered.
        vector<int> todo = {0};
        while (!todo.empty()) {
            int start = todo.back();
            todo.pop_back();
            if (start == n) return true;
            if (start + 2 <= n && nums[start] == nums[start + 1]) todo.push_back(start + 2);
            if (start + 3 <= n) {
                int a = nums[start], b = nums[start + 1], c = nums[start + 2];
                if ((a == b && b == c) || (b == a + 1 && c == b + 1)) todo.push_back(start + 3);
            }
        }
        return false;
    }
};
