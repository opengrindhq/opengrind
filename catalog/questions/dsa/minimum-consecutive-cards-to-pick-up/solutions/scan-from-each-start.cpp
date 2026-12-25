#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCardPickup(vector<int>& cards) {
        int best = -1;
        int n = cards.size();
        for (int i = 0; i < n; i++) {
            // From each starting card, extend the run until it holds a matching pair.
            unordered_set<int> seen;
            for (int j = i; j < n; j++) {
                if (seen.count(cards[j])) {
                    int length = j - i + 1;
                    if (best == -1 || length < best) best = length;
                    break;
                }
                seen.insert(cards[j]);
            }
        }
        return best;
    }
};
