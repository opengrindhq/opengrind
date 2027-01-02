#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> largestAfterWindowSort(vector<int>& order, int window) {
        vector<int> best;
        int n = order.size();
        for (int start = 0; start + window <= n; start++) {
            vector<int> candidate = order;
            sort(candidate.begin() + start, candidate.begin() + start + window);
            // Walk to the first position where the two arrays differ.
            int differs = 0;
            while (!best.empty() && differs < n - 1 && candidate[differs] == best[differs]) differs++;
            if (best.empty() || candidate[differs] > best[differs]) best = candidate;
        }
        return best;
    }
};
