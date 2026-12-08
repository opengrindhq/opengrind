#include <algorithm>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
    // Entries are (key, index, version). The low heap stores negated values, so its top is the largest low value.
    using Entry = tuple<long long, int, int>;
    using MinHeap = priority_queue<Entry, vector<Entry>, greater<Entry>>;

    vector<int> nums;
    MinHeap low, high;
    vector<int> version, side;
    vector<char> inside;
    long long sizes[2] = {0, 0};
    long long sums[2] = {0, 0};

    MinHeap& heapOf(int which) { return which == 0 ? low : high; }

    // Drops stale entries from the top of a heap.
    void clean(int want) {
        MinHeap& heap = heapOf(want);
        while (!heap.empty()) {
            int idx = get<1>(heap.top()), ver = get<2>(heap.top());
            if (inside[idx] && side[idx] == want && version[idx] == ver) return;
            heap.pop();
        }
    }

    void place(int idx, int want) {
        version[idx]++;
        side[idx] = want;
        long long v = nums[idx];
        long long key = want == 0 ? -v : v;
        heapOf(want).push(Entry(key, idx, version[idx]));
        sizes[want]++;
        sums[want] += v;
    }

    void rebalance() {
        long long half = (sizes[0] + sizes[1] + 1) / 2;
        while (sizes[0] > half) {
            clean(0);
            int idx = get<1>(low.top());
            low.pop();
            sizes[0]--;
            sums[0] -= nums[idx];
            place(idx, 1);
        }
        while (sizes[0] < half) {
            clean(1);
            int idx = get<1>(high.top());
            high.pop();
            sizes[1]--;
            sums[1] -= nums[idx];
            place(idx, 0);
        }
    }

public:
    long long minMoves(vector<int>& nums_in, int x, int k) {
        nums = nums_in;
        int n = nums.size();
        version.assign(n, 0);
        side.assign(n, 0);
        inside.assign(n, 0);
        vector<long long> cost(n - x + 1, 0);
        for (int i = 0; i < n; i++) {
            clean(1);
            inside[i] = 1;
            // A new value joins the upper half only when it is above the smallest value there.
            bool upper = !high.empty() && nums[i] > (long long)get<0>(high.top());
            place(i, upper ? 1 : 0);
            if (i >= x) {
                int j = i - x;
                inside[j] = 0;
                sizes[side[j]]--;
                sums[side[j]] -= nums[j];
            }
            rebalance();
            if (i >= x - 1) {
                clean(0);
                long long median = -get<0>(low.top());
                cost[i - x + 1] = (median * sizes[0] - sums[0]) + (sums[1] - median * sizes[1]);
            }
        }
        const long long INF = 1LL << 62;
        vector<long long> best(n + 1, 0);
        for (int t = 0; t < k; t++) {
            vector<long long> cur(n + 1, INF);
            long long run = INF;
            for (int i = 0; i <= n; i++) {
                if (i >= x) run = min(run, best[i - x] + cost[i - x]);
                cur[i] = run;
            }
            best = cur;
        }
        return best[n];
    }
};
