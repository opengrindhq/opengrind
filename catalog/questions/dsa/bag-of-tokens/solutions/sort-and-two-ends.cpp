#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int bagOfTokensScore(vector<int>& tokens, int power) {
        vector<int> sorted(tokens);
        sort(sorted.begin(), sorted.end());
        int low = 0, high = (int)sorted.size() - 1;
        int score = 0, best = 0;
        while (low <= high) {
            if (power >= sorted[low]) {
                power -= sorted[low];
                low++;
                score++;
                best = max(best, score);
            } else if (score > 0 && low < high) {
                power += sorted[high];
                high--;
                score--;
            } else {
                break;
            }
        }
        return best;
    }
};
