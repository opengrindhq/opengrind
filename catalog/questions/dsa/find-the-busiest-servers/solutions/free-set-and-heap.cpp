#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> busiestServers(int k, vector<int>& arrival, vector<int>& load) {
        // Fenwick tree over server numbers 1..k, counting the free servers.
        vector<int> tree(k + 1, 0);
        for (int i = 1; i <= k; i++) tree[i] = i & -i;
        int top = 1;
        while (top * 2 <= k) top *= 2;

        auto update = [&](int i, int delta) {
            for (; i <= k; i += i & -i) tree[i] += delta;
        };
        auto prefix = [&](int i) {
            int total = 0;
            for (; i > 0; i -= i & -i) total += tree[i];
            return total;
        };
        auto kthFree = [&](int rank) {
            int pos = 0;
            for (int step = top; step > 0; step >>= 1) {
                if (pos + step <= k && tree[pos + step] < rank) {
                    pos += step;
                    rank -= tree[pos];
                }
            }
            return pos + 1;
        };

        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> busy;
        vector<int> handled(k, 0);
        for (int i = 0; i < (int)arrival.size(); i++) {
            int start = i % k;
            long long t = arrival[i];
            while (!busy.empty() && busy.top().first <= t) {
                update(busy.top().second + 1, 1);
                busy.pop();
            }
            if ((int)busy.size() == k) continue;  // dropped: nobody takes it
            int before = prefix(start);  // free servers numbered below the preferred one
            // Skip those, or wrap to the lowest free server when none lies ahead.
            int pick = k - (int)busy.size() > before ? before + 1 : 1;
            int server = kthFree(pick) - 1;
            update(server + 1, -1);
            long long finish = t + load[i];
            busy.push({finish, server});
            handled[server]++;
        }

        int best = *max_element(handled.begin(), handled.end());
        vector<int> busiest;
        for (int s = 0; s < k; s++)
            if (handled[s] == best) busiest.push_back(s);
        return busiest;
    }
};
