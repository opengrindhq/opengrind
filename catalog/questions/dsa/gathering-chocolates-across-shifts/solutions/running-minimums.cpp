#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& nums, int x) {
        int n = nums.size();
        vector<long long> best(nums.begin(), nums.end());
        long long answer = 0;
        for (long long v : best) answer += v;
        for (int k = 1; k < n; k++) {
            // After k shifts, kind i sits on the chocolate that started at position (i - k) mod n.
            for (int i = 0; i < n; i++) {
                best[i] = min(best[i], (long long)nums[(i - k + n) % n]);
            }
            long long total = (long long)k * x;
            for (long long v : best) total += v;
            answer = min(answer, total);
        }
        return answer;
    }
};
