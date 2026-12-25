#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSumOfLengths(vector<int>& arr, int target) {
        const int INF = 1000000000;
        int n = arr.size();

        // shortestBy[i]: the length of the shortest target-sum run that ends at or before index i
        vector<int> shortestBy(n, INF);
        int best = INF;
        int left = 0;
        long long window = 0;
        for (int right = 0; right < n; right++) {
            window += arr[right];
            while (window > target) {
                window -= arr[left];
                left++;
            }
            if (window == target) {
                int length = right - left + 1;
                best = min(best, length);
            }
            shortestBy[right] = best;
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
            if (window == target) {
                int length = right - left + 1;
                // The partner must finish before this run starts.
                if (left > 0 && shortestBy[left - 1] < INF) {
                    int total = length + shortestBy[left - 1];
                    answer = min(answer, total);
                }
            }
        }
        return answer == INF ? -1 : answer;
    }
};
