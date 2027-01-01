#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> circularGameLosers(int n, int k) {
        vector<int> caught = {1};
        int holder = 1;
        for (int turn = 1;; turn++) {
            int places = turn * k;
            for (int step = 0; step < places; step++) {
                holder++;
                if (holder > n) holder = 1;
            }
            if (find(caught.begin(), caught.end(), holder) != caught.end()) break;
            caught.push_back(holder);
        }
        vector<int> losers;
        for (int friendId = 1; friendId <= n; friendId++) {
            if (find(caught.begin(), caught.end(), friendId) == caught.end()) losers.push_back(friendId);
        }
        return losers;
    }
};
