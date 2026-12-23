#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minDays(vector<int>& bloomDay, int m, int k) {
        if ((long long)m * k > (long long)bloomDay.size()) return -1;
        int day = *min_element(bloomDay.begin(), bloomDay.end());
        while (true) {
            int bouquets = countBouquets(bloomDay, k, day);
            if (bouquets >= m) return day;
            day++;  // by the last bloom day the whole row is in bloom, which is always enough
        }
    }

private:
    int countBouquets(const vector<int>& bloomDay, int k, int day) {
        int bouquets = 0;
        int run = 0;
        for (int bloom : bloomDay) {
            run = bloom <= day ? run + 1 : 0;
            if (run == k) {
                bouquets++;
                run = 0;
            }
        }
        return bouquets;
    }
};
