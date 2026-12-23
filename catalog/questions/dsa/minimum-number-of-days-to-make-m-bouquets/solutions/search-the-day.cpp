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
            int bouquets = countBouquets(bloomDay, m, k, mid);
            if (bouquets == m) {
                high = mid;  // every later day has enough too; mid may still be the earliest
            } else {
                low = mid + 1;  // mid is too early, so every earlier day is too
            }
        }
        return low;
    }

private:
    int countBouquets(const vector<int>& bloomDay, int m, int k, int day) {
        int bouquets = 0;
        int run = 0;
        for (int bloom : bloomDay) {
            run = bloom <= day ? run + 1 : 0;
            if (run == k) {
                bouquets++;
                run = 0;
                if (bouquets == m) break;  // enough: no need to read the rest of the row
            }
        }
        return bouquets;
    }
};
