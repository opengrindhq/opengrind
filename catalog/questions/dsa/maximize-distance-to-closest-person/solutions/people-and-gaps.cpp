#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistToClosest(vector<int>& seats) {
        int n = seats.size();
        int first = -1;
        int last = -1;
        int best = 0;
        for (int i = 0; i < n; i++) {
            if (seats[i] == 1) {
                if (first < 0) {
                    first = i;
                } else {
                    best = max(best, (i - last) / 2);
                }
                last = i;
            }
        }
        return max(best, max(first, n - 1 - last));
    }
};
