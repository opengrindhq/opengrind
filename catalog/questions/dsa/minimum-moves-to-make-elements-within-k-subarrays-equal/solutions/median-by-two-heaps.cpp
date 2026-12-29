#include <algorithm>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
    // Entries are (key, index, version). low stores negated values, so its largest value is on top.
    using Entry = tuple<long long, int, int>;
    using MinHeap = priority_queue<Entry, vector<Entry>, greater<Entry>>;

    vector<int> nums;
    MinHeap low, high;         // the smaller and the larger half of the block
    vector<int> version, side; // how often each index was placed, and its half: 0 = low, 1 = high
    vector<char> inside;       // whether each index is in the block now
    long long sizes[2] = {0, 0}; // how many numbers of the block are in each half
    long long sums[2] = {0, 0};  // and what they add up to

    MinHeap& heapOf(int which) { return which == 0 ? low : high; }

    // Throws away entries that no longer count, until the top is one that does.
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

    // low holds half of the block, rounded up.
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
        // cost[start]: the fewest moves that make the block starting there equal.
        vector<long long> cost(n - x + 1, 0);
        for (int i = 0; i < n; i++) {
            int gone = i - x;  // the index that leaves the block
            clean(1);
            inside[i] = 1;
            // A new value joins the larger half only when it is above the smallest value there.
            bool upper = !high.empty() && nums[i] > (long long)get<0>(high.top());
            place(i, upper ? 1 : 0);
            if (gone >= 0) {
                inside[gone] = 0;
                sizes[side[gone]]--;
                sums[side[gone]] -= nums[gone];
            }
            rebalance();
            if (i >= x - 1) {
                clean(0);
                long long median = -get<0>(low.top());
                long long up = median * sizes[0] - sums[0];    // moves that raise the smaller half
                long long down = sums[1] - median * sizes[1];  // moves that lower the larger half
                cost[i - x + 1] = up + down;
            }
        }

        // best[end]: the fewest moves for the blocks chosen so far, all inside the first `end` numbers.
        const long long INF = 1LL << 62;
        vector<long long> best(n + 1, 0);
        for (int used = 1; used <= k; used++) {
            vector<long long> cur(n + 1, INF);
            for (int end = x; end <= n; end++) {
                // Leave number end - 1 out, or end a block there and put the others in front of it.
                cur[end] = min(cur[end - 1], best[end - x] + cost[end - x]);
            }
            best = cur;
        }
        return best[n];
    }
};
