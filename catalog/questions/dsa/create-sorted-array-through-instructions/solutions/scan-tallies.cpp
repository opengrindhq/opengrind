#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int createSortedArray(vector<int>& instructions) {
        const long long MOD = 1000000007LL;
        int size = *max_element(instructions.begin(), instructions.end());
        vector<int> tally(size + 1, 0);  // tally[v]: how many times v is in the container
        long long cost = 0;
        for (int value : instructions) {
            int less = 0;
            for (int v = 1; v < value; v++) {
                less += tally[v];
            }
            int greater = 0;
            for (int v = value + 1; v <= size; v++) {
                greater += tally[v];
            }
            cost = (cost + min(less, greater)) % MOD;
            tally[value]++;
        }
        return (int)cost;
    }
};
