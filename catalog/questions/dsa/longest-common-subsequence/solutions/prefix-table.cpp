#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestCommonSubsequence(string text1, string text2) {
        int n = (int)text2.size();
        vector<int> above(n + 1, 0);
        for (char a : text1) {
            vector<int> row(n + 1, 0);
            for (int j = 1; j <= n; j++) {
                if (a == text2[j - 1]) {
                    row[j] = above[j - 1] + 1;
                } else if (above[j] >= row[j - 1]) {
                    row[j] = above[j];
                } else {
                    row[j] = row[j - 1];
                }
            }
            above = row;
        }
        return above[n];
    }
};
