#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> distance(vector<int>& nums) {
        int n = nums.size();
        map<int, vector<int>> positions;
        for (int i = 0; i < n; i++) positions[nums[i]].push_back(i);
        vector<long long> arr(n, 0);
        for (auto& entry : positions) {
            vector<int>& group = entry.second;
            long long m = group.size();
            long long total = 0;
            for (int i : group) total += i;
            long long before = 0;  // the sum of the positions already passed in this group
            for (long long p = 0; p < m; p++) {
                long long i = group[p];
                long long left = i * p - before;
                long long right = (total - before - i) - i * (m - 1 - p);
                arr[i] = left + right;
                before += i;
            }
        }
        return arr;
    }
};
