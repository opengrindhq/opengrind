#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> generateAbbreviations(string word) {
        vector<string> result;
        string written;  // the form so far, shared by every call
        walk(word, 0, false, written, result);
        return result;
    }

private:
    void walk(const string& word, size_t i, bool lastWasNumber, string& written, vector<string>& result) {
        if (i == word.size()) {
            string form = written;
            result.push_back(form);
            return;
        }
        size_t before = written.size();
        written.push_back(word[i]);  // keep this letter
        walk(word, i + 1, false, written, result);
        written.resize(before);
        if (!lastWasNumber) {  // two numbers in a row would read as one
            for (size_t end = i + 1; end <= word.size(); end++) {
                size_t length = end - i;
                written += to_string(length);  // replace the run from i up to end
                walk(word, end, true, written, result);
                written.resize(before);
            }
        }
    }
};
