#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int intersectionSizeTwo(vector<vector<int>>& intervals) {
        vector<vector<int>> sorted = intervals;
        sort(sorted.begin(), sorted.end(), [](const vector<int>& x, const vector<int>& y) {
            return x[1] != y[1] ? x[1] < y[1] : x[0] > y[0];
        });
        // a < b are the two largest numbers chosen so far; -2 is below every start.
        int a = -2, b = -2, size = 0;
        for (const vector<int>& iv : sorted) {
            int start = iv[0], end = iv[1];
            if (start > b) {
                a = end - 1;
                b = end;
                size += 2;
            } else if (start > a) {
                a = b;
                b = end;
                size += 1;
            }
        }
        return size;
    }
};
