#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    long long pickGifts(vector<int>& gifts, int k) {
        vector<int> piles = gifts;
        for (int second = 0; second < k; second++) {
            int pick = 0;
            for (int i = 1; i < (int)piles.size(); i++) {
                if (piles[i] > piles[pick]) pick = i;  // a tie keeps the earlier pile; either gives the same total
            }
            int before = piles[pick];
            int after = (int)sqrt((double)before);
            piles[pick] = after;
        }
        long long total = 0;
        for (int pile : piles) total += pile;
        return total;
    }
};
