#include <string>
using namespace std;

class Solution {
public:
    string answerString(string word, int numFriends) {
        if (numFriends == 1) return word;
        int n = word.size(), longest = n - numFriends + 1;
        string best;
        for (int i = 0; i < n; i++) {
            string piece = word.substr(i, longest);
            if (piece > best) best = piece;
        }
        return best;
    }
};
