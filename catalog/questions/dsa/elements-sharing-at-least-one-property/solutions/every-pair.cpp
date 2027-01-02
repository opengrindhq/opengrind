#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sharedPropertyIds(vector<vector<int>>& elements) {
        int n = elements.size();
        vector<bool> found(n, false);
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int p = 0; p < 3; p++) {
                    int mine = elements[i][p + 1];
                    int theirs = elements[j][p + 1];
                    if (mine == theirs) {
                        found[i] = true;
                        found[j] = true;
                        break;
                    }
                }
            }
        }
        vector<int> result;
        for (int i = 0; i < n; i++) {
            if (found[i]) result.push_back(elements[i][0]);
        }
        sort(result.begin(), result.end());
        return result;
    }
};
