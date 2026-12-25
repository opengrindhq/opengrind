#include <vector>
using namespace std;

class Solution {
public:
    bool canArrange(vector<int>& arr, int k) {
        int n = arr.size();
        vector<bool> used(n, false);
        for (int i = 0; i < n; i++) {
            int partner = -1;
            if (used[i]) continue;
            for (int j = i + 1; j < n; j++) {
                if (used[j]) continue;
                int total = arr[i] + arr[j]; // at most 2 * 10^9 either way, so it fits
                if (total % k == 0) {
                    partner = j;
                    break;
                }
            }
            if (partner < 0) return false;
            used[i] = true;
            used[partner] = true;
        }
        return true;
    }
};
