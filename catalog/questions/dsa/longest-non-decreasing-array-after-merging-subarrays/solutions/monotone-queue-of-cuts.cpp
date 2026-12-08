#include <deque>
#include <vector>
using namespace std;

class Solution {
public:
    int longestNondecreasingLength(vector<int>& nums) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        vector<int> pieces(n + 1, 0);
        vector<long long> last(n + 1, 0);
        deque<int> queue = {0};
        for (int i = 1; i <= n; i++) {
            while (queue.size() >= 2 && prefix[queue[1]] + last[queue[1]] <= prefix[i]) {
                queue.pop_front();
            }
            int j = queue.front();
            pieces[i] = pieces[j] + 1;
            last[i] = prefix[i] - prefix[j];
            long long key = prefix[i] + last[i];
            while (!queue.empty() && prefix[queue.back()] + last[queue.back()] >= key) {
                queue.pop_back();
            }
            queue.push_back(i);
        }
        return pieces[n];
    }
};
