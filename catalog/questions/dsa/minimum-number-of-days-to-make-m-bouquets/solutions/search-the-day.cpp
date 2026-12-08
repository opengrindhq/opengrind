#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minDays(vector<int>& bloomDay, int m, int k) {
        if ((long long)m * k > (long long)bloomDay.size()) return -1;
        int low = *min_element(bloomDay.begin(), bloomDay.end());
        int high = *max_element(bloomDay.begin(), bloomDay.end());
        while (low < high) {
            int mid = low + (high - low) / 2;
            if (canMake(bloomDay, m, k, mid)) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }

private:
    bool canMake(const vector<int>& bloomDay, int m, int k, int day) {
        int bouquets = 0;
        int run = 0;
        for (int bloom : bloomDay) {
            run = bloom <= day ? run + 1 : 0;
            if (run == k) {
                bouquets++;
                run = 0;
                if (bouquets == m) return true;
            }
        }
        return false;
    }
};
