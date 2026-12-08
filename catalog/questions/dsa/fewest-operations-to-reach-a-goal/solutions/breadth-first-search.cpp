#include <vector>
using namespace std;

class Solution {
public:
    int minimumOperations(vector<int>& nums, int start, int goal) {
        vector<int> steps(1001, -1);
        steps[start] = 0;
        vector<int> queue = {start};
        for (size_t head = 0; head < queue.size(); head++) {
            int x = queue[head];
            for (int num : nums) {
                for (int y : {x + num, x - num, x ^ num}) {
                    if (y == goal) return steps[x] + 1;
                    if (y >= 0 && y <= 1000 && steps[y] == -1) {
                        steps[y] = steps[x] + 1;
                        queue.push_back(y);
                    }
                }
            }
        }
        return -1;
    }
};
