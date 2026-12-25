#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findPoisonedDuration(vector<int>& timeSeries, int duration) {
        unordered_set<int> poisoned;
        for (int start : timeSeries) {
            for (int second = start; second < start + duration; second++) {
                poisoned.insert(second);
            }
        }
        return (int)poisoned.size();
    }
};
