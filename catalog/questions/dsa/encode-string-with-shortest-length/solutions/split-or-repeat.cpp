#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string encodeString(string s) {
        int n = s.size();
        // best[i][j] is the shortest encoding of s[i..j].
        vector<vector<string>> best(n, vector<string>(n));
        for (int j = 0; j < n; j++) {
            best[j][j] = s.substr(j, 1);
            for (int i = j - 1; i >= 0; i--) {
                string piece = s.substr(i, j - i + 1);
                int size = piece.size();
                string form = piece;
                for (int k = i; k < j; k++) {
                    string join = best[i][k] + best[k + 1][j]; // cut after place k
                    if (join.size() < form.size()) form = join;
                }
                // Where the piece first shows up again in itself written twice: its shortest repeating part.
                int part = (piece + piece).find(piece, 1);
                if (part < size) {
                    string repeated = to_string(size / part) + "[" + best[i][i + part - 1] + "]";
                    if (repeated.size() < form.size()) form = repeated;
                }
                best[i][j] = form;
            }
        }
        return best[0][n - 1];
    }
};
