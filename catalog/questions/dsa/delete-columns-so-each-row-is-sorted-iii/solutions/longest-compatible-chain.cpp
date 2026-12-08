#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minDeletionSize(vector<string>& strs) {
        int m = strs[0].size();
        vector<int> longest(m, 1);
        for (int j = 0; j < m; j++) {
            for (int i = 0; i < j; i++) {
                bool ok = true;
                for (const string& row : strs) {
                    if (row[i] > row[j]) {
                        ok = false;
                        break;
                    }
                }
                if (ok) longest[j] = max(longest[j], longest[i] + 1);
            }
        }
        return m - *max_element(longest.begin(), longest.end());
    }
};
