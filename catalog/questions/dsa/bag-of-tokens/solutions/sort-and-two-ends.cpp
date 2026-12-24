#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int bagOfTokensScore(vector<int>& tokens, int power) {
        vector<int> ordered(tokens);
        sort(ordered.begin(), ordered.end());
        int low = 0, high = (int)ordered.size() - 1;
        int score = 0, best = 0;
        while (low <= high) {
            int cheapest = ordered[low], dearest = ordered[high];
            if (power >= cheapest) {
                power -= cheapest;
                low++;
                score++;
                best = max(best, score);
            } else if (score > 0 && low < high) {
                // dearest is at least cheapest, so the next pass buys this point back.
                power += dearest;
                high--;
                score--;
            } else {
                break;
            }
        }
        return best;
    }
};
