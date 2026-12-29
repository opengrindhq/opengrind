#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumEffort(vector<vector<int>>& tasks) {
        // A task's margin is the energy it needs but doesn't spend. The widest margin goes first,
        // while the least has been spent.
        vector<vector<int>> order = tasks;
        sort(order.begin(), order.end(), [](const vector<int>& a, const vector<int>& b) {
            return a[1] - a[0] > b[1] - b[0];
        });
        long long best = 0, spent = 0;
        for (const vector<int>& t : order) {
            int actual = t[0], minimum = t[1];
            long long need = spent + minimum;
            best = max(best, need);
            spent += actual;
        }
        return (int)best;
    }
};
