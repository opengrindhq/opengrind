#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSumAfterPartitioning(vector<int>& arr, int k) {
        int n = arr.size();
        vector<long long> best(n + 1, 0);  // best[i]: the largest total for the first i elements
        for (int i = 1; i <= n; i++) {
            for (int length = 1; length <= min(k, i); length++) {
                int start = i - length;
                // Find the piece's largest value by reading all of it again.
                long long biggest = 0;
                for (int t = start; t < i; t++) {
                    if (arr[t] > biggest) {
                        biggest = arr[t];
                    }
                }
                long long piece = length * biggest;
                long long before = best[start];
                long long total = before + piece;
                best[i] = max(best[i], total);
            }
        }
        return best[n];
    }
};
