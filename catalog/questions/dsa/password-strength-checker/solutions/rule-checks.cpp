#include <string>
#include <vector>
using namespace std;

class Solution {
    const string LOWER = "abcdefghijklmnopqrstuvwxyz";
    const string UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    const string DIGITS = "0123456789";

    bool onlyFrom(const string& text, const string& kind) {
        for (size_t at = 0; at < text.size(); at++) {
            if (kind.find(text[at]) == string::npos) return false;  // one character of another kind is enough
        }
        return true;
    }

public:
    vector<string> checkPasswords(vector<string>& passwords, vector<string>& commonWords) {
        vector<string> result;
        for (const string& pw : passwords) {
            bool tooShort = pw.size() < 6;
            bool allDigits = onlyFrom(pw, DIGITS);
            bool allLower = onlyFrom(pw, LOWER);
            bool allUpper = onlyFrom(pw, UPPER);
            bool hasWord = false;
            for (const string& word : commonWords) {
                size_t start = pw.find(word);  // where the word begins, or npos
                if (start != string::npos) {
                    hasWord = true;
                    break;
                }
            }
            bool weak = tooShort || allDigits || allLower || allUpper || hasWord;
            result.push_back(weak ? "weak" : "strong");
        }
        return result;
    }
};
