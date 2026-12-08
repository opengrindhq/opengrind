#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> fallingSquares(vector<vector<int>>& positions) {
        int n = positions.size();
        vector<long long> lefts(n), sides(n), tops(n);
        vector<int> answer(n);
        long long best = 0;
        for (int i = 0; i < n; i++) {
            long long left = positions[i][0];
            long long side = positions[i][1];
            long long right = left + side;
            long long base = 0;
            for (int j = 0; j < i; j++) {
                if (lefts[j] < right && left < lefts[j] + sides[j]) base = max(base, tops[j]);
            }
            lefts[i] = left;
            sides[i] = side;
            tops[i] = base + side;
            best = max(best, tops[i]);
            answer[i] = (int)best;
        }
        return answer;
    }
};
