#include <vector>
using namespace std;

class Solution {
public:
    int numFriendRequests(vector<int>& ages) {
        vector<long long> count(121, 0);
        for (int age : ages) count[age]++;
        long long total = 0;
        for (int x = 1; x <= 120; x++) {
            if (count[x] == 0) continue;
            for (int y = 1; y <= x; y++) {
                // Half of x plus seven, doubled to stay in whole numbers.
                if (2 * y <= x + 14 || (y > 100 && x < 100)) continue;
                long long same_age = (y == x) ? 1 : 0;  // a person never asks themselves
                total += count[x] * (count[y] - same_age);
            }
        }
        return (int)total;
    }
};
