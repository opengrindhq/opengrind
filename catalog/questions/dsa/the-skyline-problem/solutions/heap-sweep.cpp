#include <algorithm>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> getSkyline(vector<vector<int>>& buildings) {
        vector<tuple<long long, long long, long long>> events;  // (x, negated height, right edge)
        for (auto& b : buildings) {
            events.emplace_back(b[0], -(long long)b[2], b[1]);
            events.emplace_back(b[1], 0LL, 0LL);
        }
        sort(events.begin(), events.end());
        // (negated height, right edge); the ground is a sentinel that never ends.
        priority_queue<pair<long long, long long>, vector<pair<long long, long long>>, greater<>> heap;
        heap.push({0LL, 1LL << 62});
        vector<vector<long long>> keys;
        for (auto& [x, negHeight, right] : events) {
            while (heap.top().second <= x) heap.pop();
            if (negHeight != 0) heap.push({negHeight, right});
            long long height = -heap.top().first;
            if (!keys.empty() && keys.back()[1] == height) continue;
            // Never two points at one x. In this order the first edge at x already settles the height.
            if (!keys.empty() && keys.back()[0] == x) {
                keys.back()[1] = height;
                if (keys.size() > 1 && keys[keys.size() - 2][1] == height) keys.pop_back();
            } else {
                keys.push_back({x, height});
            }
        }
        vector<vector<int>> out;
        for (auto& k : keys) out.push_back({(int)k[0], (int)k[1]});
        return out;
    }
};
