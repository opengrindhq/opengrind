#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxJumps(vector<int>& arr, int d) {
        int n = arr.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return arr[a] < arr[b]; });
        vector<int> best(n, 0);
        for (int i : order) {
            int first = max(0, i - d);
            int last = min(n - 1, i + d);
            vector<int> landings;
            for (int j = i + 1; j <= last && arr[j] < arr[i]; j++) {
                landings.push_back(j);
            }
            for (int j = i - 1; j >= first && arr[j] < arr[i]; j--) {
                landings.push_back(j);
            }
            int longest = 0;
            for (int spot : landings) {
                longest = max(longest, best[spot]);
            }
            best[i] = 1 + longest;
        }
        return *max_element(best.begin(), best.end());
    }
};
