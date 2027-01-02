#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    // Best total for the values from start to the end, cut into exactly `parts` parts.
    int bestFrom(const vector<int>& values, int start, int parts) {
        int n = values.size();
        if (parts == 1) {
            unordered_set<int> rest(values.begin() + start, values.end());
            return (int)rest.size();
        }
        int best = 0;
        unordered_set<int> seen;
        // The next part is values[start..end-1]. Leave one value for each later part.
        for (int end = start + 1; end <= n - parts + 1; end++) {
            seen.insert(values[end - 1]);
            int score = (int)seen.size();
            best = max(best, score + bestFrom(values, end, parts - 1));
        }
        return best;
    }

public:
    int maxDiversity(vector<int>& values, int k) {
        return bestFrom(values, 0, k);
    }
};
