#include <vector>
using namespace std;

class Solution {
public:
    int numPairsDivisibleBy60(vector<int>& time) {
        vector<int> counts(60, 0);  // counts[s]: earlier songs that are s seconds past a whole minute
        int total = 0;
        for (int length : time) {
            int leftover = length % 60;
            int partner = (60 - leftover) % 60;  // the last % 60 turns 60 into 0
            int found = counts[partner];
            total += found;
            counts[leftover]++;  // after the lookup, so a song never pairs with itself
        }
        return total;
    }
};
