#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> distance(vector<int>& nums) {
        int n = nums.size();
        unordered_map<int, vector<int>> positions;  // value -> its positions, in increasing order
        for (int j = 0; j < n; j++) positions[nums[j]].push_back(j);
        vector<long long> arr(n, 0);
        for (auto& entry : positions) {
            vector<int>& group = entry.second;
            long long m = group.size();
            long long total = 0;
            for (int i : group) total += i;
            long long before = 0;  // the sum of the positions already passed in this group
            for (long long p = 0; p < m; p++) {
                long long i = group[p];
                long long ahead = m - 1 - p;         // p positions are passed, this many are still ahead
                long long after = total - before - i;  // the sum of the positions still ahead
                long long leftBlock = p * i;
                long long rightBlock = ahead * i;
                long long left = leftBlock - before;
                long long right = after - rightBlock;
                arr[i] = left + right;
                before += i;
            }
        }
        return arr;
    }
};
