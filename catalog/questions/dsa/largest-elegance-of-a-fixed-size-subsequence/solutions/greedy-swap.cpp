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
        long long best = total + distinct * distinct;
        for (int i = k; i < (int)ordered.size() && !dups.empty(); i++) {
            int cat = ordered[i][1];
            if (seen[cat]) continue;
            seen[cat] = 1;
            distinct++;
            total += ordered[i][0] - dups.back();
            dups.pop_back();
            best = max(best, total + distinct * distinct);
        }
        return best;
    }
};
