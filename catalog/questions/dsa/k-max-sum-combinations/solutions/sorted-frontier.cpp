#include <algorithm>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> kMaxSumCombinations(vector<int>& a, vector<int>& b, int k) {
        sort(a.begin(), a.end());
        sort(b.begin(), b.end());
        int n = a.size();
        priority_queue<tuple<int, int, int>> pq;
        for (int i = 0; i < n; i++) pq.push(make_tuple(a[i] + b[n - 1], i, n - 1));
        vector<int> out;
        for (int t = 0; t < k; t++) {
            auto [s, i, j] = pq.top();
            pq.pop();
            out.push_back(s);
            if (j > 0) pq.push(make_tuple(a[i] + b[j - 1], i, j - 1));
        }
        return out;
    }
};
