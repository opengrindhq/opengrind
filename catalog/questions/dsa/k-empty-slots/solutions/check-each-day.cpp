#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int kEmptySlots(vector<int>& bulbs, int k) {
        int n = bulbs.size();
        vector<bool> lit(n + 1, false);  // lit[p]: is lamp p on? place 0 is unused
        for (int day = 1; day <= n; day++) {
            int lamp = bulbs[day - 1];
            lit[lamp] = true;
            for (int partner : {lamp - k - 1, lamp + k + 1}) {
                if (partner < 1 || partner > n || !lit[partner]) continue;
                int left = min(lamp, partner), right = max(lamp, partner);
                int stop = left + 1;  // the first lit lamp after the left end
                while (!lit[stop]) stop++;
                if (stop == right) return day;  // every lamp between them is dark
            }
        }
        return -1;
    }
};
