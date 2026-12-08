#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    int countValidWords(string sentence) {
        int count = 0;
        size_t i = 0, n = sentence.size();
        while (i < n) {
            if (sentence[i] == ' ') {
                i++;
                continue;
            }
            size_t start = i;
            while (i < n && sentence[i] != ' ') i++;
            if (isValid(sentence.substr(start, i - start))) count++;
        }
        return count;
    }

private:
    static bool isValid(const string& token) {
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
