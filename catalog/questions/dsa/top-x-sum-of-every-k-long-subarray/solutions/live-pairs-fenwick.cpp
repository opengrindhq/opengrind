#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> findXSum(vector<int>& nums, int k, int x) {
        int n = nums.size();
        vector<int> values(nums);
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        int m = values.size();
        vector<int> ids(n);
        for (int i = 0; i < n; i++) ids[i] = lower_bound(values.begin(), values.end(), nums[i]) - values.begin();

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

        // Pass 2: a Fenwick tree over the ranks holds the live pairs: how many, and their count * value.
        vector<long long> treeN(size + 1, 0), treeS(size + 1, 0);
        vector<int> place(m, 0);  // the rank of each value's live pair, 0 when it isn't in the window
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
                change(place[v], -1, -(long long)old * values[v]);
                live--;
                total -= (long long)old * values[v];
            }
            cnt[v] = next;
            place[v] = next ? rankOf(next, v) : 0;
            if (next) {
                change(place[v], 1, (long long)next * values[v]);
                live++;
                total += (long long)next * values[v];
            }
        };
        int top = 1;  // the biggest power of two that is at most size
        while (top * 2 <= size) top *= 2;
        vector<long long> result;
        result.reserve(n - k + 1);
        for (int i = 0; i < n; i++) {
            if (i >= k) {
                int gone = ids[i - k];
                setCount(gone, cnt[gone] - 1);
            }
            int came = ids[i];
            setCount(came, cnt[came] + 1);
            if (i < k - 1) continue;
            long long drop = live - x;
            if (drop <= 0) {
                result.push_back(total);
                continue;
            }
            // Walk down the tree to add up the lowest `drop` live pairs.
            int pos = 0;
            long long left = drop, acc = 0;
            for (int step = top; step > 0; step /= 2) {
                int nxt = pos + step;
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
