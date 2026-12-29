#include <vector>
using namespace std;

class Solution {
public:
    int countFairIndexes(vector<int>& a, vector<int>& b) {
        int n = a.size();
        int count = 0;
        // k stops at n - 2, so the right parts are never empty.
        for (int k = 0; k < n - 1; k++) {
            long long leftA = 0, leftB = 0;
            for (int i = 0; i <= k; i++) {
                leftA += a[i];
                leftB += b[i];
            }
            long long rightA = 0, rightB = 0;
            for (int i = k + 1; i < n; i++) {
                rightA += a[i];
                rightB += b[i];
            }
            if (leftA == rightA && leftA == leftB && leftA == rightB) count++;
        }
        return count;
    }
};
