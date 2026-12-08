#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rangeMin(vector<int>& finish_times, vector<vector<int>>& queries) {
        int n = finish_times.size();
        vector<vector<int>> table;
        table.push_back(finish_times);
        for (int size = 1; 2 * size <= n; size *= 2) {
            const vector<int>& prev = table.back();
            vector<int> cur(n - 2 * size + 1);
            for (int i = 0; i < (int)cur.size(); i++) cur[i] = min(prev[i], prev[i + size]);
            table.push_back(cur);
        }
        vector<int> answers;
        for (auto& q : queries) {
            int left = q[0], right = q[1];
            int k = 31 - __builtin_clz(right - left + 1);
            answers.push_back(min(table[k][left], table[k][right - (1 << k) + 1]));
        }
        return answers;
    }
};
