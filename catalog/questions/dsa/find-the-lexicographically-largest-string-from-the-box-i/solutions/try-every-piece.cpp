#include <string>
using namespace std;

class Solution {
public:
    string answerString(string word, int numFriends) {
        int n = word.size(), others = numFriends - 1;
        string best;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j <= n; j++) {
                int before = i, after = n - j;
                // A side with letters needs at least one friend, and every friend needs at least one letter.
                int fewest = (before > 0) + (after > 0);
                int most = before + after;
                if (fewest <= others && others <= most) {
                    string piece = word.substr(i, j - i);
                    if (piece > best) best = piece;
                }
            }
        }
        return best;
    }
};
