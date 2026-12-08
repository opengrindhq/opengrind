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
            if (best.empty() || candidate > best) best = candidate;
        }
        return best;
    }
};
