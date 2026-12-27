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
                bool fits = true;
                for (const string& row : strs) {
                    if (row[i] > row[j]) {
                        fits = false;
                        break;
                    }
                }
                if (fits) longest[j] = max(longest[j], longest[i] + 1);
            }
        }
        int most = *max_element(longest.begin(), longest.end());
        return m - most;
    }
};
