#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string findTheString(vector<vector<int>>& lcp) {
        int n = lcp.size();
        vector<int> group(n, -1);
        int groups = 0;
        for (int i = 0; i < n; i++) {
            if (group[i] >= 0) continue;
            if (groups == 26) return "";
            group[i] = groups;
            for (int j = i + 1; j < n; j++)
                if (group[j] < 0 && lcp[i][j] > 0) group[j] = groups;
            groups++;
        }
        vector<int> below(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            vector<int> row(n + 1, 0);
            for (int j = n - 1; j >= 0; j--)
                if (group[i] == group[j]) row[j] = below[j + 1] + 1;
            for (int j = 0; j < n; j++)
                if (row[j] != lcp[i][j]) return "";
            below = row;
        }
        string word(n, 'a');
        for (int i = 0; i < n; i++) word[i] = char('a' + group[i]);
        return word;
    }
};
