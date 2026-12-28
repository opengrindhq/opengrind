#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int maxRemoval(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        vector<vector<int>> starts(n);
        for (auto& query : queries) {
            starts[query[0]].push_back(query[1]);
        }
        // Max-heap of right ends for the queries that have started and are not chosen yet.
        priority_queue<int> heap;
        // ends[k] counts the chosen queries whose coverage stops just before index k.
        vector<int> ends(n + 1, 0);
        int active = 0, chosen = 0;
        for (int i = 0; i < n; i++) {
            for (int right : starts[i]) {
                heap.push(right);
            }
            active -= ends[i];
            int need = nums[i] - active;
            while (need > 0) {
                while (!heap.empty() && heap.top() < i) {
                    heap.pop();
                }
                if (heap.empty()) {
                    return -1;
                }
                int furthest = heap.top();
                heap.pop();
                chosen++;
                active++;
                ends[furthest + 1]++;
                need--;
            }
        }
        return (int)queries.size() - chosen;
    }
};
