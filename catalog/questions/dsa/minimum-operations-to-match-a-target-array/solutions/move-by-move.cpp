#include <vector>
using namespace std;

class Solution {
public:
    long long minimumOperations(vector<int>& nums, vector<int>& target) {
        int n = nums.size();
        vector<int> now = nums;
        long long moves = 0;
        for (int start = 0; start < n; start++) {
            while (now[start] != target[start]) {
                int step = now[start] < target[start] ? 1 : -1;
                // Stretch the run over every neighbor that still has to go the same way.
                int end = start;
                while (end + 1 < n && (target[end + 1] - now[end + 1]) * step > 0) end++;
                for (int i = start; i <= end; i++) now[i] += step;
                moves++;
            }
        }
        return moves;
    }
};
