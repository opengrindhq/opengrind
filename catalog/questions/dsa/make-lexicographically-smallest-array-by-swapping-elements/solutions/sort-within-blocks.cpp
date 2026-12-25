#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> lexicographicallySmallestArray(vector<int>& nums, int limit) {
        int n = nums.size();
        vector<int> order(n);  // positions, from smallest value to largest
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        sort(order.begin(), order.end(), [&](int a, int b) { return nums[a] < nums[b]; });
        vector<int> ranked(n);
        for (int i = 0; i < n; i++) {
            ranked[i] = nums[order[i]];
        }
        vector<int> answer = nums;
        int start = 0;
        for (int end = 1; end <= n; end++) {
            int last = ranked[end - 1];  // the largest value in the block so far
            int gap = end < n ? ranked[end] - last : limit + 1;  // nothing left: the block must end
            if (gap > limit) {
                vector<int> positions(order.begin() + start, order.begin() + end);
                sort(positions.begin(), positions.end());
                for (int t = 0; t < end - start; t++) {
                    int pos = positions[t];
                    int value = ranked[start + t];
                    answer[pos] = value;
                }
                start = end;
            }
        }
        return answer;
    }
};
