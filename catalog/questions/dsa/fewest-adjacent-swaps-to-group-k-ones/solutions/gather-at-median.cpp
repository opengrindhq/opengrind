#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMoves(vector<int>& nums, int k) {
        // The j-th one (from 0) has shifted position p - j; gathering makes a window's shifted positions equal.
        vector<long long> adjusted;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] == 1) adjusted.push_back(i - (long long)adjusted.size());
        }
        int count = adjusted.size();
        vector<long long> pref(count + 1, 0);
        for (int i = 0; i < count; i++) pref[i + 1] = pref[i] + adjusted[i];

        long long best = LLONG_MAX;
        for (int i = 0; i + k <= count; i++) {
            int mid = i + k / 2;
            long long left = adjusted[mid] * (mid - i) - (pref[mid] - pref[i]);
            long long right = (pref[i + k] - pref[mid + 1]) - adjusted[mid] * (i + k - 1 - mid);
            best = min(best, left + right);
        }
        return best;
    }
};
