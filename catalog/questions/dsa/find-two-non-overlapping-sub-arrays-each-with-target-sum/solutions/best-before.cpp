#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSumOfLengths(vector<int>& arr, int target) {
        const int INF = 1000000000;
        int n = arr.size();

        // shortest[i]: the shortest target-sum subarray that ends at or before index i
        vector<int> shortest(n, INF);
        int best = INF;
        int left = 0;
        long long window = 0;
        for (int right = 0; right < n; right++) {
            window += arr[right];
            while (window > target) {
                window -= arr[left];
                left++;
            }
            if (window == target) best = min(best, right - left + 1);
            shortest[right] = best;
        }

        int answer = INF;
        left = 0;
        window = 0;
        for (int right = 0; right < n; right++) {
            window += arr[right];
            while (window > target) {
                window -= arr[left];
                left++;
            }
            if (window == target && left > 0 && shortest[left - 1] < INF) {
                answer = min(answer, (right - left + 1) + shortest[left - 1]);
            }
        }
        return answer >= INF ? -1 : answer;
    }
};
