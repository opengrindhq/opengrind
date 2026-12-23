#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shortestCommonSupersequence(string str1, string str2) {
        int n = str1.size(), m = str2.size();
        // shared[i][j] is the most letters str1[i:] and str2[j:] can share in order.
        vector<vector<int>> shared(n + 1, vector<int>(m + 1, 0));
        for (int i = n - 1; i >= 0; i--) {
            for (int j = m - 1; j >= 0; j--) {
                char a = str1[i], b = str2[j];
                int most;
                if (a == b) {
                    int corner = shared[i + 1][j + 1];
                    most = corner + 1;
                } else {
                    int below = shared[i + 1][j], right = shared[i][j + 1];
                    most = max(below, right);
                }
                shared[i][j] = most;
            }
        }
        string out;
        int i = 0, j = 0;
        while (i < n && j < m) {
            char a = str1[i], b = str2[j];
            if (a == b) {
                out += a;
                i++;
                j++;
            } else {
                int below = shared[i + 1][j], right = shared[i][j + 1];
                if (below >= right) {
                    out += a;
                    i++;
                } else {
                    out += b;
                    j++;
                }
            }
        }
        // At most one of the two words has letters left.
        string rest = str1.substr(i) + str2.substr(j);
        out += rest;
        return out;
    }
};
