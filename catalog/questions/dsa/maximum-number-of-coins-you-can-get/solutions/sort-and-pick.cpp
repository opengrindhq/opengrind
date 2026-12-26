#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maxCoins(vector<int>& piles) {
        sort(piles.begin(), piles.end());
        int total = 0;
        int n = piles.size() / 3;
        // The n smallest piles go to the third participant.
        for (int i = n; i < piles.size(); i += 2) {
            int yours = piles[i]; // the next pile up goes to the first participant
            total += yours;
        }
        return total;
    }
};
