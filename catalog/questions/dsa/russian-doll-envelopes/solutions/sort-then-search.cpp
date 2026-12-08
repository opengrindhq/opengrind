#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEnvelopes(vector<vector<int>>& envelopes) {
        // Equal widths sort tallest first, so a tied envelope can never extend a run that started with its twin.
        sort(envelopes.begin(), envelopes.end(), [](const vector<int>& a, const vector<int>& b) {
            if (a[0] != b[0]) return a[0] < b[0];
            return a[1] > b[1];
        });
        // tails[k] is the smallest height that ends a nest of k + 1 envelopes.
        vector<int> tails;
        for (const auto& e : envelopes) {
            auto it = lower_bound(tails.begin(), tails.end(), e[1]);
            if (it == tails.end()) {
                tails.push_back(e[1]);
            } else {
                *it = e[1];
            }
        }
        return (int)tails.size();
    }
};
