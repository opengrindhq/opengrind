#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> unmarkedSumArray(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) {
            return nums[a] != nums[b] ? nums[a] < nums[b] : a < b;
        });

        vector<bool> marked(n, false);
        long long total = 0;
        for (int x : nums) total += x;
        int pointer = 0;
        vector<long long> answer;
        for (auto& q : queries) {
            int index = q[0], k = q[1];
            if (!marked[index]) {
                marked[index] = true;
                total -= nums[index];
            }
            int taken = 0;
            while (taken < k && pointer < n) {
                int i = order[pointer++];
                if (!marked[i]) {
                    marked[i] = true;
                    total -= nums[i];
                    taken++;
                }
            }
            answer.push_back(total);
        }
        return answer;
    }
};
