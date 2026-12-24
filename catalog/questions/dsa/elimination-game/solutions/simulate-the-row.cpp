#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lastRemaining(int n) {
        vector<int> row(n);
        for (int i = 0; i < n; i++) row[i] = i + 1;
        bool fromLeft = true;
        while (row.size() > 1) {
            vector<int> kept;
            if (fromLeft) {
                for (int i = 1; i < (int)row.size(); i += 2) kept.push_back(row[i]);
            } else {
                for (int i = (int)row.size() - 2; i >= 0; i -= 2) kept.push_back(row[i]);
                reverse(kept.begin(), kept.end());
            }
            row = kept;
            fromLeft = !fromLeft;
        }
        return row[0];
    }
};
