#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxOfMins(vector<int>& arr) {
        int n = arr.size();
        const long long NONE = -1000000000000000000LL;
        vector<int> left(n, -1), right(n, n);
        vector<int> open;
        for (int i = 0; i < n; i++) {
            while (!open.empty() && arr[open.back()] >= arr[i]) {
                right[open.back()] = i;
                open.pop_back();
            }
            left[i] = open.empty() ? -1 : open.back();
            open.push_back(i);
        }
        vector<long long> best(n + 2, NONE);
        for (int i = 0; i < n; i++) {
            int span = right[i] - left[i] - 1;
            best[span] = max(best[span], (long long)arr[i]);
        }
        for (int k = n - 1; k >= 1; k--) best[k] = max(best[k], best[k + 1]);
        vector<int> out;
        for (int k = 1; k <= n; k++) out.push_back((int)best[k]);
        return out;
    }
};
