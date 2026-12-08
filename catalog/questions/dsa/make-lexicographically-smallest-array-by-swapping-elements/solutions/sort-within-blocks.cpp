#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> lexicographicallySmallestArray(vector<int>& nums, int limit) {
        int n = nums.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        sort(order.begin(), order.end(), [&](int a, int b) { return nums[a] < nums[b]; });
        vector<int> answer = nums;
        int start = 0;
        for (int end = 1; end <= n; end++) {
            if (end == n || (long long)nums[order[end]] - nums[order[end - 1]] > limit) {
                vector<int> positions(order.begin() + start, order.begin() + end);
                vector<int> values;
                for (int p : positions) {
                    values.push_back(nums[p]);
                }
                sort(positions.begin(), positions.end());
                sort(values.begin(), values.end());
                for (size_t t = 0; t < positions.size(); t++) {
                    answer[positions[t]] = values[t];
                }
                start = end;
            }
        }
        return answer;
    }
};
