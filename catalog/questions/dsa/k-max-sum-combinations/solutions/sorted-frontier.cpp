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
        priority_queue<tuple<int, int, int>> heap;
        // Start every row at its largest partner, then walk each row down one step at a time.
        vector<int> heads(n);
        for (int i = 0; i < n; i++) heads[i] = a[i] + b[n - 1];
        for (int i = 0; i < n; i++) heap.push(make_tuple(heads[i], i, n - 1));
        vector<int> out;
        for (int t = 0; t < k; t++) {
            auto [best, i, j] = heap.top();
            heap.pop();
            out.push_back(best);
            if (j > 0) {
                int partner = b[j - 1];
                int lower = a[i] + partner;
                heap.push(make_tuple(lower, i, j - 1));
            }
        }
        return out;
    }
};
