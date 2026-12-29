#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSubarraySum(vector<int>& nums) {
        const long long NEG = -1000000000000000000LL;
        int n = nums.size();
        int size = 1;
        while (size < n) size *= 2;
        vector<long long> total(2 * size, 0), pre(2 * size, NEG), suf(2 * size, NEG), best(2 * size, NEG);
        auto pull = [&](int i) {
            int l = 2 * i, r = l + 1;
            total[i] = total[l] + total[r];
            pre[i] = max(pre[l], total[l] + pre[r]);
            suf[i] = max(suf[r], total[r] + suf[l]);
            long long inside = max(best[l], best[r]), crossing = suf[l] + pre[r];
            best[i] = max(inside, crossing);
        };
        auto setLeaf = [&](int i, long long value, bool present) {
            int j = size + i;
            if (present) {
                total[j] = pre[j] = suf[j] = best[j] = value;
            } else {
                total[j] = 0;
                pre[j] = suf[j] = best[j] = NEG;
            }
            for (j /= 2; j >= 1; j /= 2) pull(j);
        };
        for (int i = 0; i < n; i++) {
            int j = size + i;
            total[j] = pre[j] = suf[j] = best[j] = nums[i];
        }
        for (int i = size - 1; i >= 1; i--) pull(i);
        long long answer = best[1];
        map<int, vector<int>> positions;
        for (int i = 0; i < n; i++) positions[nums[i]].push_back(i);
        for (auto& entry : positions) {
            for (int i : entry.second) setLeaf(i, 0, false);
            answer = max(answer, best[1]);
            for (int i : entry.second) setLeaf(i, nums[i], true);
        }
        return answer;
    }
};
