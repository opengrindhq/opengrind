#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minInterval(vector<vector<int>>& intervals, vector<int>& queries) {
        vector<vector<int>> byStart = intervals;
        sort(byStart.begin(), byStart.end());
        vector<int> order(queries.size());
        for (int i = 0; i < (int)queries.size(); i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return queries[a] < queries[b]; });
        // (size, right) of the intervals that have started by the current query, smallest size on top.
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> openHeap;
        vector<int> answers(queries.size(), -1);
        size_t p = 0;
        for (int i : order) {
            int q = queries[i];
            while (p < byStart.size() && byStart[p][0] <= q) {
                int left = byStart[p][0], right = byStart[p][1];
                int size = right - left + 1;
                openHeap.push({size, right});
                p++;
            }
            // An interval that ended before q cannot contain any later query, so drop it.
            while (!openHeap.empty() && openHeap.top().second < q) openHeap.pop();
            if (!openHeap.empty()) {
                int smallest = openHeap.top().first;
                answers[i] = smallest;
            }
        }
        return answers;
    }
};
