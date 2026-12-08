#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool validSquare(vector<int>& p1, vector<int>& p2, vector<int>& p3, vector<int>& p4) {
        vector<vector<int>*> points = {&p1, &p2, &p3, &p4};
        vector<long long> d;
        for (int i = 0; i < 4; i++) {
            for (int j = i + 1; j < 4; j++) {
                long long dx = (*points[i])[0] - (*points[j])[0];
                long long dy = (*points[i])[1] - (*points[j])[1];
                d.push_back(dx * dx + dy * dy);  // squared, so no square roots are needed
            }
        }
        sort(d.begin(), d.end());
        return d[0] > 0 && d[0] == d[1] && d[1] == d[2] && d[2] == d[3] && d[4] == d[5] && d[4] == 2 * d[0];
    }
};
