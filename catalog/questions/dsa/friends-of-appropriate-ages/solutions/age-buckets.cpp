#include <vector>
using namespace std;

class Solution {
public:
    int numFriendRequests(vector<int>& ages) {
        vector<int> count(121, 0);
        for (int age : ages) count[age]++;
        int total = 0;  // at most 20,000 × 19,999, which fits
        for (int x = 1; x <= 120; x++) {
            if (count[x] == 0) continue;
            int limit = x / 2 + 7;  // y is a whole number, so rounding the limit down changes nothing
            for (int y = 1; y <= x; y++) {
                if (y <= limit || (y > 100 && x < 100)) continue;
                int same_age = (y == x) ? 1 : 0;  // a person never asks themselves
                int sent = count[x] * (count[y] - same_age);
                total += sent;
            }
        }
        return total;
    }
};
