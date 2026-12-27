#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> prioritySchedule(vector<int>& burst, vector<int>& priority) {
        int n = burst.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        // Highest priority first; equal priorities keep the lower position first.
        sort(order.begin(), order.end(), [&](int a, int b) {
            if (priority[a] != priority[b]) return priority[a] > priority[b];
            return a < b;
        });
        vector<int> waiting(n), turnaround(n);
        int elapsed = 0;
        for (int i : order) {
            waiting[i] = elapsed;
            elapsed += burst[i];
            turnaround[i] = elapsed;
        }
        return {waiting, turnaround};
    }
};
