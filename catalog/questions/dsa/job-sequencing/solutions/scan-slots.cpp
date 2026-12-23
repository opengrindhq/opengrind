#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> jobSequencing(vector<vector<int>>& jobs) {
        int n = jobs.size();
        // slots[s] holds the profit of the job in slot s; 0 means the slot is free. Slot 0 stands for "no slot".
        vector<int> slots(n + 1, 0);
        int count = 0, total = 0;
        vector<vector<int>> ordered = jobs;
        sort(ordered.begin(), ordered.end(),
             [](const vector<int>& x, const vector<int>& y) { return x[2] > y[2]; });
        for (auto& job : ordered) {
            int deadline = job[1], profit = job[2];
            int slot = min(deadline, n);
            while (slot > 0 && slots[slot] > 0) slot--;
            if (slot > 0) {
                slots[slot] = profit;
                count++;
                total += profit;
            }
        }
        return {count, total};
    }
};
