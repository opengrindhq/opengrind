#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numRescueBoats(vector<int>& people, int limit) {
        vector<int> weights = people;
        sort(weights.begin(), weights.end());
        int light = 0, heavy = (int)weights.size() - 1, boats = 0;
        while (light <= heavy) {
            int lightest = weights[light];
            int heaviest = weights[heavy];
            int total = lightest + heaviest;
            // The heaviest person always takes a boat; the lightest joins them only if the pair fits.
            if (total <= limit) light++;
            heavy--;
            boats++;
        }
        return boats;
    }
};
