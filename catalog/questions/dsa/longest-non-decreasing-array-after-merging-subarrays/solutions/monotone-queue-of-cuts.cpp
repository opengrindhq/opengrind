#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int longestNondecreasingLength(vector<int>& nums) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);  // prefix[i]: the sum of the first i numbers
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        vector<int> blocks(n + 1, 0);       // blocks[i]: the most blocks the first i numbers can form
        vector<long long> last(n + 1, 0);   // last[i]: the smallest last block that goes with it
        vector<long long> ready = {0};      // ready[i]: a block may start at cut i once the total reaches this
        deque<int> queue = {0};  // cuts still worth using, their ready totals rising from front to back
        for (int i = 1; i <= n; i++) {
            long long total = prefix[i];
            while (queue.size() >= 2 && ready[queue[1]] <= total) {
                queue.pop_front();  // a later cut is ready too, now and from here on
            }
            int cut = queue.front();
            blocks[i] = blocks[cut] + 1;
            last[i] = total - prefix[cut];
            ready.push_back(total + last[i]);
            while (!queue.empty() && ready[queue.back()] >= ready[i]) {
                queue.pop_back();  // cut i is later, and ready no later
            }
            queue.push_back(i);
        }
        return blocks[n];
    }
};
