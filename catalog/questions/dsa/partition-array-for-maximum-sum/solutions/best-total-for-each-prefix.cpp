#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSumAfterPartitioning(vector<int>& arr, int k) {
        int n = arr.size();
        vector<long long> best(n + 1, 0);  // best[i]: the largest total for the first i elements
        for (int i = 1; i <= n; i++) {
            long long biggest = 0;
            // The last piece ends at i. Grow it one element to the left at a time.
            for (int length = 1; length <= min(k, i); length++) {
                int start = i - length;
                biggest = max(biggest, (long long)arr[start]);
                long long piece = length * biggest;
                long long before = best[start];
                long long total = before + piece;
                best[i] = max(best[i], total);
            }
        }
        return best[n];
    }
};
