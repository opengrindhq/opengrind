#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sharedPropertyIds(vector<vector<int>>& elements) {
        int n = elements.size();
        vector<bool> found(n, false);
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                vector<int>& a = elements[i];
                vector<int>& b = elements[j];
                for (int p = 1; p <= 3; p++) {
                    if (a[p] == b[p]) {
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
