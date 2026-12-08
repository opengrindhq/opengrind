#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitAfterRemoval(vector<int>& nums) {
        int n = nums.size();
        vector<long long> pre(n + 1, 0);
        for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
        long long total = pre[n];
        unordered_map<long long, int> first, last;
        for (int s = 1; s <= n - 2; s++) first.emplace(pre[s], s);
        for (int s = 2; s <= n - 1; s++) last[pre[s]] = s;
        for (int r = 0; r < n; r++) {
            long long x = nums[r];
            if ((total + x) % 2 == 0) {
                auto it = last.find((total + x) / 2);
                if (it != last.end() && it->second > r) return true;
            }
            if ((total - x) % 2 == 0) {
                auto it = first.find((total - x) / 2);
                if (it != first.end() && it->second <= r) return true;
            }
        }
        return false;
    }
};
