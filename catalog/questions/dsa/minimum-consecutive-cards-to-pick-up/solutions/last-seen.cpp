#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCardPickup(vector<int>& cards) {
        unordered_map<int, int> lastAt;
        int best = -1;
        for (int j = 0; j < (int)cards.size(); j++) {
            int value = cards[j];
            auto found = lastAt.find(value);
            if (found != lastAt.end()) {
                int last = found->second;  // the nearest earlier card with this value
                int length = j - last + 1;
                if (best == -1 || length < best) best = length;
            }
            lastAt[value] = j;
        }
        return best;
    }
};
