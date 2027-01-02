#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFinal(vector<int>& values) {
        int n = values.size();
        if (n == 1) return values[0];
        int best = INT_MIN;
        for (int taken = 1; taken < n - 1; taken++) {
            int joined = values[taken - 1] + values[taken + 1];
            vector<int> shorter(values.begin(), values.begin() + taken - 1);
            shorter.push_back(joined);
            shorter.insert(shorter.end(), values.begin() + taken + 2, values.end());
            int result = maxFinal(shorter);
            best = max(best, result);
        }
        return best;
    }
};
