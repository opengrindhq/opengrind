#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumEffort(vector<vector<int>>& tasks) {
        vector<vector<int>> order = tasks;
        sort(order.begin(), order.end(), [](const vector<int>& a, const vector<int>& b) {
            return a[1] - a[0] > b[1] - b[0];
        });
        long long best = 0, spent = 0;
        for (const vector<int>& t : order) {
            best = max(best, spent + t[1]);
            spent += t[0];
        }
        return (int)best;
    }
};
