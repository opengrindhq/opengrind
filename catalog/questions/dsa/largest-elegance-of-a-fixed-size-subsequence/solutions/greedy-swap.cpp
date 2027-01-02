#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long findMaximumElegance(vector<vector<int>>& items, int k) {
        vector<vector<int>> ordered = items;
        sort(ordered.begin(), ordered.end(),
             [](const vector<int>& a, const vector<int>& b) { return a[0] > b[0]; });
        vector<char> seen(items.size() + 1, 0);
        // Profits of taken items whose category was already covered. The smallest is last.
        vector<long long> dups;
        long long total = 0;
        long long distinct = 0;
        for (int i = 0; i < k; i++) {
            total += ordered[i][0];
            int cat = ordered[i][1];
            if (seen[cat]) {
                dups.push_back(ordered[i][0]);
            } else {
                seen[cat] = 1;
                distinct++;
            }
        }
        long long topK = total + distinct * distinct;
        long long best = topK;
        for (int i = k; i < (int)ordered.size() && !dups.empty(); i++) {
            int cat = ordered[i][1];
            if (seen[cat]) continue;
            // Swap the smallest repeat for an item that brings a new category.
            seen[cat] = 1;
            distinct++;
            long long givenUp = dups.back();
            dups.pop_back();
            total += ordered[i][0] - givenUp;
            long long elegance = total + distinct * distinct;
            best = max(best, elegance);
        }
        return best;
    }
};
