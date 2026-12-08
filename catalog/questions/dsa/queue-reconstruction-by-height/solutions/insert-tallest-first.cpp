#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> reconstructQueue(vector<vector<int>>& people) {
        vector<vector<int>> sorted = people;
        sort(sorted.begin(), sorted.end(), [](const vector<int>& x, const vector<int>& y) {
            if (x[0] != y[0]) return x[0] > y[0];
            return x[1] < y[1];
        });
        vector<vector<int>> queue;
        for (const auto& p : sorted) {
            queue.insert(queue.begin() + p[1], p);
        }
        return queue;
    }
};
