#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int timeRequiredToBuy(vector<int>& tickets, int k) {
        int target = tickets[k];
        int total = 0;
        for (int i = 0; i < (int)tickets.size(); i++) {
            int t = tickets[i];
            // Anyone behind k misses the last round: k buys before them in it and is done.
            int cap = i <= k ? target : target - 1;
            int share = min(t, cap);
            total += share;
        }
        return total;
    }
};
