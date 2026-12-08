#include <vector>
using namespace std;

class Solution {
public:
    bool isUniqueOrder(int n, vector<vector<int>>& relations) {
        vector<vector<int>> tallerThan(n);
        vector<int> above(n, 0);
        for (auto& r : relations) {
            tallerThan[r[0]].push_back(r[1]);
            above[r[1]]++;
        }
        vector<int> ready;
        for (int p = 0; p < n; p++)
            if (above[p] == 0) ready.push_back(p);
        int placed = 0;
        while (!ready.empty()) {
            if (ready.size() > 1) return false;
            int p = ready.back();
            ready.pop_back();
            placed++;
            for (int q : tallerThan[p]) {
                if (--above[q] == 0) ready.push_back(q);
            }
        }
        return placed == n;
    }
};
