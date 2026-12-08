#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> allUniqueInRanges(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        vector<int> prev(n, -1);
        unordered_map<int, int> last;
        for (int i = 0; i < n; i++) {
            auto it = last.find(nums[i]);
            if (it != last.end()) prev[i] = it->second;
            last[nums[i]] = i;
        }
        vector<vector<int>> table;
        table.push_back(prev);
        for (int k = 1; (1 << k) <= n; k++) {
            int half = 1 << (k - 1);
            const vector<int>& row = table.back();
            vector<int> next(n - (1 << k) + 1);
            for (int i = 0; i < (int)next.size(); i++) next[i] = max(row[i], row[i + half]);
            table.push_back(next);
        }
        vector<bool> res;
        for (auto& q : queries) {
            int l = q[0], r = q[1];
            int len = r - l + 1;
            int j = 0;
            while ((1 << (j + 1)) <= len) j++;
            int top = max(table[j][l], table[j][r - (1 << j) + 1]);
            res.push_back(top < l);
        }
        return res;
    }
};
