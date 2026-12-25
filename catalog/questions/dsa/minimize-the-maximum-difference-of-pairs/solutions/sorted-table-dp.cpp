#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimizeMax(vector<int>& nums, int p) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        const int inf = INT_MAX;  // too few values for that many pairs
        // row[k] is the smallest widest gap that k pairs can have, using only the first i sorted values.
        vector<int> older(p + 1, inf);  // the first 0 values
        older[0] = 0;
        vector<int> prior = older;  // the first 1 value
        vector<int> row = older;
        for (int i = 2; i <= (int)values.size(); i++) {
            int left = values[i - 2];
            int right = values[i - 1];
            int gap = right - left;
            for (int k = 1; k <= p; k++) {
                int skip = prior[k];        // the newest value stays alone
                int before = older[k - 1];  // or it pairs with the value before it, on top of k - 1 pairs
                int widest = max(before, gap);
                row[k] = min(skip, widest);
            }
            older = prior;
            prior = row;
        }
        return prior[p];
    }
};
