#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maxCount(vector<int>& banned, int n, int maxSum) {
        unordered_set<int> blocked(banned.begin(), banned.end());
        long long total = 0;
        int count = 0;
        for (int x = 1; x <= n; x++) {
            if (blocked.count(x)) continue;
            // Every larger number is bigger still, so none of them fits either.
            if (total + x > maxSum) break;
            total += x;
            count++;
        }
        return count;
    }
};
