#include <vector>
using namespace std;

class Solution {
public:
    int addRungs(vector<int>& rungs, int dist) {
        long long added = 0;
        long long height = 0;
        for (int rung : rungs) {
            long long gap = rung - height;
            if (gap > dist) added += (gap - 1) / dist;
            height = rung;
        }
        return (int)added;
    }
};
