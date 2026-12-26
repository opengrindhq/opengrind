#include <cctype>
#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countValidWords(string sentence) {
        vector<string> tokens;
        istringstream pieces(sentence);
        string piece;
        while (pieces >> piece) tokens.push_back(piece);
        int count = 0;
        for (const string& token : tokens) {
            if (isValidWord(token)) count++;
        }
        return count;
    }

private:
    static bool isValidWord(const string& token) {
        int hyphens = 0, marks = 0;
        int n = (int)token.size();
        for (int i = 0; i < n; i++) {
            char ch = token[i];
            if (isdigit((unsigned char)ch)) return false;
            if (ch == '-') {
                hyphens++;
                if (hyphens > 1 || i == 0 || i == n - 1) return false;
                if (!islower((unsigned char)token[i - 1]) || !islower((unsigned char)token[i + 1])) return false;
            } else if (ch == '!' || ch == '.' || ch == ',') {
                marks++;
                if (marks > 1 || i != n - 1) return false;
            }
        }
        return true;
    }
};
