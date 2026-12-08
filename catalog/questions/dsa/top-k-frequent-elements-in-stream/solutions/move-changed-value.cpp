#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> topKStream(vector<int>& nums, int k) {
        unordered_map<int, int> counts;
        vector<int> top;
        vector<vector<int>> out;
        for (int x : nums) {
            int c = ++counts[x];
            auto it = find(top.begin(), top.end(), x);
            if (it != top.end()) top.erase(it);
            size_t pos = 0;
            while (pos < top.size()) {
                int t = top[pos];
                int ct = counts[t];
                if (ct > c || (ct == c && t < x)) pos++;
                else break;
            }
            top.insert(top.begin() + pos, x);
            if ((int)top.size() > k) top.resize(k);
            out.push_back(top);
        }
        return out;
    }
};
