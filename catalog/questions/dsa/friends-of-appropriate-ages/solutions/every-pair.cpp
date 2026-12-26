#include <vector>
using namespace std;

class Solution {
public:
    int numFriendRequests(vector<int>& ages) {
        int n = ages.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            int x = ages[i];
            int limit = x / 2 + 7;  // y is a whole number, so rounding the limit down changes nothing
            int sent = 0;
            for (int j = 0; j < n; j++) {
                int y = ages[j];
                if (i == j || y <= limit || y > x || (y > 100 && x < 100)) continue;
                sent++;
            }
            total += sent;
        }
        return total;
    }
};
