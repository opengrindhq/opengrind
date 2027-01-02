#include <vector>
using namespace std;

class Solution {
public:
    bool canChoose(vector<vector<int>>& groups, vector<int>& nums) {
        int n = nums.size();
        int pos = 0;  // the first index no piece has used or passed
        for (const vector<int>& group : groups) {
            int size = group.size();
            int start = -1;
            for (int s = pos; s + size <= n; s++) {
                int matched = 0;
                while (matched < size && nums[s + matched] == group[matched]) matched++;
                if (matched == size) {
                    start = s;
                    break;
                }
            }
            if (start < 0) return false;
            pos = start + size;  // the next group begins after this piece
        }
        return true;
    }
};
