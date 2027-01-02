#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string answerString(string word, int numFriends) {
        if (numFriends == 1) return word;
        int n = word.size(), longest = n - numFriends + 1;
        string best;
        for (int i = 0; i < n; i++) {
            int end = min(n, i + longest);
            string piece = word.substr(i, end - i);
            if (piece > best) best = piece;
        }
        return best;
    }
};
