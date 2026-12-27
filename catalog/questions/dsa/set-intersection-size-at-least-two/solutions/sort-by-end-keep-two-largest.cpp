#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int intersectionSizeTwo(vector<vector<int>>& intervals) {
        // Earliest end first. Intervals with the same end take the larger start first.
        vector<vector<int>> ordered = intervals;
        sort(ordered.begin(), ordered.end(), [](const vector<int>& x, const vector<int>& y) {
            return x[1] != y[1] ? x[1] < y[1] : x[0] > y[0];
        });
        // prev < last are the two largest numbers picked so far; -2 is below every start.
        int prev = -2, last = -2, size = 0;
        for (const vector<int>& iv : ordered) {
            int start = iv[0], end = iv[1];
            if (start > last) {
                // Neither pick lies inside, so take the last two numbers of this interval.
                prev = end - 1;
                last = end;
                size += 2;
            } else if (start > prev) {
                // Only the larger pick lies inside, so one more number, the end, is enough.
                prev = last;
                last = end;
                size += 1;
            }
        }
        return size;
    }
};
