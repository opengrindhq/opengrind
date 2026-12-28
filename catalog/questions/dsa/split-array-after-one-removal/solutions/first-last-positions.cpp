#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitAfterRemoval(vector<int>& nums) {
        int n = nums.size();
        vector<long long> pre(n + 1, 0);  // pre[s]: the sum of the first s values
        for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
        long long total = pre[n];
        // A cut at s has s values of nums on its left.
        unordered_map<long long, int> first, last;
        for (int s = 1; s <= n - 2; s++) first.emplace(pre[s], s);
        for (int c = 2; c <= n - 1; c++) last[pre[c]] = c;
        for (int r = 0; r < n; r++) {
            long long x = nums[r];
            long long rest = total - x;
            bool odd = rest % 2 != 0;
            if (odd) continue;
            long long half = rest / 2;
            long long withX = half + x;  // the running total at a cut after x still counts x
            auto after = last.find(withX);
            auto before = first.find(half);
            int late = after == last.end() ? 0 : after->second;     // 0: no such cut
            int early = before == first.end() ? n : before->second;  // n: no such cut
            if (late > r || early <= r) return true;
        }
        return false;
    }
};
