#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestKDistinctWindow(vector<int>& values, int k) {
        vector<int> best;
        int n = (int)values.size();
        for (int left = 0; left < n; left++) {
            unordered_set<int> seen;
            for (int right = left; right < n; right++) {
                seen.insert(values[right]);
                if ((int)seen.size() == k) {
                    int length = right - left + 1;
                    if (best.empty() || length < best[1] - best[0] + 1) best = {left, right};
                    break;
                }
            }
        }
        return best.empty() ? vector<int>{-1, -1} : best;
    }
};
