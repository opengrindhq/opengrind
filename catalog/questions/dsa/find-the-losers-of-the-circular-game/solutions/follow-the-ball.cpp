#include <vector>
using namespace std;

class Solution {
public:
    vector<int> circularGameLosers(int n, int k) {
        vector<bool> received(n, false);
        int pos = 0;
        received[pos] = true;
        for (int turn = 1;; turn++) {
            pos = (pos + turn * k) % n;
            if (received[pos]) break;
            received[pos] = true;
        }
        vector<int> losers;
        for (int i = 0; i < n; i++) {
            if (!received[i]) losers.push_back(i + 1);
        }
        return losers;
    }
};
