#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int finalX(int start, vector<vector<int>>& props) {
        long long x = start;
        long long top = 0;
        for (auto& prop : props) top = max(top, (long long)max(prop[1], prop[3]));
        top++;  // above every prop
        while (true) {
            int best = -1;
            long long bestNum = 0, bestDen = 1;
            for (int i = 0; i < (int)props.size(); i++) {
                long long x1 = props[i][0], y1 = props[i][1], x2 = props[i][2], y2 = props[i][3];
                if (x < x1 || x > x2) continue;
                long long den = x2 - x1;
                long long num = y1 * den + (y2 - y1) * (x - x1);
                if (num >= top * den) continue;  // at or above the object
                if (best < 0 || num * bestDen > bestNum * den) {
                    best = i;
                    bestNum = num;
                    bestDen = den;
                }
            }
            if (best < 0) return (int)x;
            long long x1 = props[best][0], y1 = props[best][1], x2 = props[best][2], y2 = props[best][3];
            if (y1 <= y2) {
                x = x1;
                top = y1;
            } else {
                x = x2;
                top = y2;
            }
        }
    }
};
