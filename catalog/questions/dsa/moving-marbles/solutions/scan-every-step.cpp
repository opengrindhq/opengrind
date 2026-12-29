#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> moveMarbles(vector<int>& positions, vector<int>& sources, vector<int>& targets) {
        vector<int> marbles = positions;
        for (size_t s = 0; s < sources.size(); s++) {
            int src = sources[s], dst = targets[s];
            for (size_t i = 0; i < marbles.size(); i++) {
                if (marbles[i] == src) marbles[i] = dst;
            }
        }
        set<int> distinct(marbles.begin(), marbles.end());
        return vector<int>(distinct.begin(), distinct.end());
    }
};
