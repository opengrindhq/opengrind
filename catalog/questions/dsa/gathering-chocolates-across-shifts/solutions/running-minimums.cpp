#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& nums, int x) {
        int n = nums.size();
        vector<int> best = nums;  // cheapest price seen for each kind, with no shifts yet
        vector<int> arrived(n);
        long long unshifted = 0;
        for (int price : best) unshifted += price;
        long long answer = unshifted;
        for (int k = 1; k < n; k++) {
            long long buying = 0;
            for (int kind = 0; kind < n; kind++) {
                // After k shifts, a kind sits on the chocolate that started k positions before it.
                arrived[kind] = nums[(kind - k + n) % n];
                best[kind] = min(best[kind], arrived[kind]);
                buying += best[kind];
            }
            long long shifting = (long long)k * x;
            long long total = buying + shifting;
            answer = min(answer, total);
        }
        return answer;
    }
};
