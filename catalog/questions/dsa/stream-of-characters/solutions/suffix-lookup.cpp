#include <algorithm>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class StreamChecker {
    unordered_set<string> words;
    size_t longest = 0;
    string recent;

public:
    StreamChecker(vector<string>& words) : words(words.begin(), words.end()) {
        for (const string& w : words) longest = max(longest, w.size());
    }

    bool query(char letter) {
        // Keep only the letters that could still be part of a word.
        recent += letter;
        if (recent.size() > longest) recent.erase(0, 1);
        for (size_t length = 1; length <= recent.size(); length++) {
            size_t start = recent.size() - length;
            string ending = recent.substr(start);
            if (words.count(ending)) return true;
        }
        return false;
    }
};
