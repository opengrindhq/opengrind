#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> findXSum(vector<int>& nums, int k, int x) {
        int n = nums.size();
        vector<int> distinct(nums);
        sort(distinct.begin(), distinct.end());
        distinct.erase(unique(distinct.begin(), distinct.end()), distinct.end());
        int m = distinct.size();
        vector<int> ids(n);
        for (int i = 0; i < n; i++) ids[i] = lower_bound(distinct.begin(), distinct.end(), nums[i]) - distinct.begin();

        // Pass 1: every (count, value) pair a value takes as the window slides. The key count * m + id sorts by
        // count, then by value, because ids follow the values.
        vector<int> cnt(m, 0);
        vector<long long> keys(n);
        for (int i = 0; i < n; i++) {
            if (i >= k) cnt[ids[i - k]]--;
            cnt[ids[i]]++;
            keys[i] = (long long)cnt[ids[i]] * m + ids[i];
        }
        sort(keys.begin(), keys.end());
        keys.erase(unique(keys.begin(), keys.end()), keys.end());
        int size = keys.size();
        auto rankOf = [&](int c, int v) {
            return int(lower_bound(keys.begin(), keys.end(), (long long)c * m + v) - keys.begin()) + 1;
        };

        // Pass 2: a Fenwick tree over the ranks marks the live pairs and sums their count * value.
        vector<long long> treeN(size + 1, 0), treeS(size + 1, 0);
        auto change = [&](int j, long long dn, long long ds) {
            for (; j <= size; j += j & -j) {
                treeN[j] += dn;
                treeS[j] += ds;
            }
        };
        fill(cnt.begin(), cnt.end(), 0);
        long long live = 0, total = 0;
        auto setCount = [&](int v, int next) {
            int old = cnt[v];
            if (old) {
                change(rankOf(old, v), -1, -(long long)old * distinct[v]);
                live--;
                total -= (long long)old * distinct[v];
            }
            cnt[v] = next;
            if (next) {
                change(rankOf(next, v), 1, (long long)next * distinct[v]);
                live++;
                total += (long long)next * distinct[v];
            }
        };
        int step = 1;
        while (step * 2 <= size) step *= 2;
        vector<long long> result;
        result.reserve(n - k + 1);
        for (int i = 0; i < n; i++) {
            if (i >= k) setCount(ids[i - k], cnt[ids[i - k]] - 1);
            setCount(ids[i], cnt[ids[i]] + 1);
            if (i < k - 1) continue;
            long long drop = live - x;
            if (drop <= 0) {
                result.push_back(total);
                continue;
            }
            // Walk down the tree to sum the smallest `drop` live pairs.
            int pos = 0;
            long long left = drop, acc = 0;
            for (int s = step; s > 0; s >>= 1) {
                int nxt = pos + s;
                if (nxt <= size && treeN[nxt] <= left) {
                    pos = nxt;
                    left -= treeN[nxt];
                    acc += treeS[nxt];
                }
            }
            result.push_back(total - acc);
        }
        return result;
    }
};
