#include <vector>
using namespace std;

class Solution {
public:
    int numPairsDivisibleBy60(vector<int>& time) {
        vector<int> counts(60, 0);
        int total = 0;
        for (int t : time) {
            int r = t % 60;
            total += counts[(60 - r) % 60];
            counts[r]++;
        }
        return total;
    }
};
