#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxSumOfThreeSubarrays(vector<int>& nums, int k) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        int m = n - k + 1;
        vector<long long> sums(m);
        for (int s = 0; s < m; s++) {
            long long before = prefix[s], through = prefix[s + k];
            long long windowSum = through - before;
            sums[s] = windowSum;
        }

        vector<int> left(m), right(m);
        int best = 0;
        for (int i = 0; i < m; i++) {
            if (sums[i] > sums[best]) best = i;
            left[i] = best;
        }
        best = m - 1;
        for (int j = m - 1; j >= 0; j--) {
            if (sums[j] >= sums[best]) best = j;
            right[j] = best;
        }

        vector<int> answer;
        long long bestTotal = -1;
        for (int b = k; b < m - k; b++) {
            int a = left[b - k], c = right[b + k];
            long long total = sums[a] + sums[b] + sums[c];
            if (total > bestTotal) {
                bestTotal = total;
                answer = {a, b, c};
            }
        }
        return answer;
    }
};
