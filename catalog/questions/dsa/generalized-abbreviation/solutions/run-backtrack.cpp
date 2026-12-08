#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> generateAbbreviations(string word) {
        vector<string> result;
        string current;
        walk(word, 0, false, current, result);
        return result;
    }

private:
    void walk(const string& word, size_t i, bool lastWasNumber, string& current, vector<string>& result) {
        if (i == word.size()) {
            result.push_back(current);
            return;
        }
        size_t keep = current.size();
        current.push_back(word[i]);
        walk(word, i + 1, false, current, result);
        current.resize(keep);
        if (!lastWasNumber) {
            for (size_t end = i + 1; end <= word.size(); end++) {
                current += to_string(end - i);
                walk(word, end, true, current, result);
                current.resize(keep);
            }
        }
    }
};
