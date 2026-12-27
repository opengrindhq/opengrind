#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int palindromePartition(string s, int k) {
        int n = s.size();
        // changes[i][j]: letters to change in s[i..j] to make it a palindrome.
        vector<vector<int>> changes(n, vector<int>(n, 0));
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                int inner = length > 2 ? changes[i + 1][j - 1] : 0;
                int ends = s[i] != s[j] ? 1 : 0;
                changes[i][j] = inner + ends;
            }
        }
        const int INF = 1000000;
        // best[end]: fewest changes to cut the first `end` letters into the current number of pieces.
        vector<int> best(n + 1, INF);
        for (int end = 1; end <= n; end++) best[end] = changes[0][end - 1];
        for (int pieces = 2; pieces <= k; pieces++) {
            vector<int> row(n + 1, INF);
            for (int end = pieces; end <= n; end++) {
                for (int start = pieces - 1; start < end; start++) {
                    // The last piece is s[start..end-1]. The letters before it form one piece fewer.
                    int before = best[start];
                    int price = changes[start][end - 1];
                    int total = before + price;
                    row[end] = min(row[end], total);
                }
            }
            best = row;
        }
        return best[n];
    }
};
