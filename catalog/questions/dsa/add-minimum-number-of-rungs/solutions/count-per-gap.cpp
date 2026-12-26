#include <vector>
using namespace std;

class Solution {
public:
    int addRungs(vector<int>& rungs, int dist) {
        long long added = 0;
        long long height = 0;
        for (int rung : rungs) {
            long long gap = rung - height;
            if (gap > dist) {
                // The top of the gap already has a rung, so count the full climbs that end below it.
                long long need = (gap - 1) / dist;
                added += need;
            }
            height = rung;
        }
        return (int)added;
    }
};
