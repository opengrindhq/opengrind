#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> jobSequencing(vector<vector<int>>& jobs) {
        int n = jobs.size();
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
            int slot = find(min(job[1], n));
            if (slot > 0) {
                parent[slot] = slot - 1;
                count++;
                total += job[2];
            }
        }
        return {count, total};
    }
};
