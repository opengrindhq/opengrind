#include <vector>
using namespace std;

class Solution {
public:
    vector<int> insertIntoCircle(vector<int>& circle, int insertVal) {
        int n = circle.size();
        if (n == 0) return {insertVal};
        for (int k = 0; k < n; k++) {
            int cur = circle[k], nxt = circle[(k + 1) % n];
            bool fits = cur <= insertVal && insertVal <= nxt;
            bool atDrop = cur > nxt && (insertVal >= cur || insertVal <= nxt);
            if (fits || atDrop) {
                vector<int> out(circle.begin(), circle.begin() + k + 1);
                out.push_back(insertVal);
                out.insert(out.end(), circle.begin() + k + 1, circle.end());
                return out;
            }
        }
        // No drop at all means every value is equal, so any spot works.
        vector<int> out(circle.begin(), circle.begin() + 1);
        out.push_back(insertVal);
        out.insert(out.end(), circle.begin() + 1, circle.end());
        return out;
    }
};
