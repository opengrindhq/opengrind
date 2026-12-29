#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minOperations(vector<int>& a, vector<int>& b) {
        sort(a.begin(), a.end());
        sort(b.begin(), b.end());
        int n = a.size();
        // before[k]: gaps of the entries before a[k]. after[k]: gaps of those after it.
        vector<long long> before(n + 1, 0), after(n + 1, 0);
        for (int i = 0; i < n; i++) {
            long long gap = llabs((long long)a[i] - b[i]);
            before[i + 1] = before[i] + gap;
        }
        for (int j = n - 2; j >= 0; j--) {
            int right = j + 1;
            long long gap = llabs((long long)a[right] - b[right + 1]);
            after[j] = after[right] + gap;
        }
        long long best = LLONG_MAX;
        for (int k = 0; k < n; k++) {
            int source = a[k], small = b[k], large = b[k + 1];
            long long spread = max(source, large) - min(source, small);
            long long total = before[k] + spread + after[k];
            best = min(best, total);
        }
        return best + 1;
    }
};
