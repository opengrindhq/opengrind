#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int divideChocolates(vector<int>& arr, int k) {
        auto enough = [&](int target) {
            int pieces = 0, run = 0;
            for (int x : arr) {
                run += x;
                if (run >= target) {
                    pieces++;
                    run = 0;
                }
            }
            return pieces >= k + 1;
        };
        int lo = *min_element(arr.begin(), arr.end());
        int hi = 0;
        for (int x : arr) hi += x;
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            if (enough(mid)) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
};
