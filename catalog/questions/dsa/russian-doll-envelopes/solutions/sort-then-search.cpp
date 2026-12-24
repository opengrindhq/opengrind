#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEnvelopes(vector<vector<int>>& envelopes) {
        // Equal widths go tallest first, so an envelope can never follow one of its own width in a rising run.
        vector<vector<int>> ordered = envelopes;
        sort(ordered.begin(), ordered.end(), [](const vector<int>& a, const vector<int>& b) {
            if (a[0] != b[0]) return a[0] < b[0];
            return a[1] > b[1];
        });
        // tails[k] is the smallest outermost height of any nest of k + 1 envelopes so far.
        vector<int> tails;
        for (const auto& envelope : ordered) {
            int h = envelope[1];
            // Binary search for the first height kept that is not smaller than h.
            int lo = 0, hi = (int)tails.size();
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (tails[mid] < h) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            if (lo == (int)tails.size()) {
                tails.push_back(h);
            } else {
                tails[lo] = h;
            }
        }
        return (int)tails.size();
    }
};
