#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> jobSequencing(vector<vector<int>>& jobs) {
        int n = jobs.size();
        // parent[s] is s while slot s is free. A taken slot points to an earlier slot, and every slot between is taken.
        // Slot 0 stands for "no slot".
        vector<int> parent(n + 1);
        iota(parent.begin(), parent.end(), 0);
        auto find = [&](int s) {
            while (parent[s] != s) {
                parent[s] = parent[parent[s]];
                s = parent[s];
            }
            return s;
        };
        vector<vector<int>> ordered = jobs;
        sort(ordered.begin(), ordered.end(),
             [](const vector<int>& x, const vector<int>& y) { return x[2] > y[2]; });
        int count = 0, total = 0;
        for (auto& job : ordered) {
            int deadline = job[1], profit = job[2];
            int slot = find(min(deadline, n));
            if (slot > 0) {
                parent[slot] = slot - 1;
                count++;
                total += profit;
            }
        }
        return {count, total};
    }
};
