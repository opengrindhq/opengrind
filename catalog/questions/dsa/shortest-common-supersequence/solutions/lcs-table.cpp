#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string shortestCommonSupersequence(string str1, string str2) {
        int n = str1.size(), m = str2.size();
        // shared[i][j] is the longest run str1[i:] and str2[j:] can share in order.
        vector<vector<int>> shared(n + 1, vector<int>(m + 1, 0));
        for (int i = n - 1; i >= 0; i--) {
            for (int j = m - 1; j >= 0; j--) {
                if (str1[i] == str2[j]) {
                    shared[i][j] = shared[i + 1][j + 1] + 1;
                } else {
                    shared[i][j] = max(shared[i + 1][j], shared[i][j + 1]);
                }
            }
        }
        string out;
        int i = 0, j = 0;
        while (i < n && j < m) {
            if (str1[i] == str2[j]) {
                out += str1[i];
                i++;
                j++;
            } else if (shared[i + 1][j] >= shared[i][j + 1]) {
                out += str1[i];
                i++;
            } else {
                out += str2[j];
                j++;
            }
        }
        out += str1.substr(i);
        out += str2.substr(j);
        return out;
    }
};
