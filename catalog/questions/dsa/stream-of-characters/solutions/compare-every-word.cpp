#include <string>
#include <vector>
using namespace std;

class StreamChecker {
    vector<string> words;
    string stream;

public:
    StreamChecker(vector<string>& words) : words(words) {}

    bool query(char letter) {
        stream += letter;
        // Try every word against the end of the whole stream.
        for (size_t i = 0; i < words.size(); i++) {
            const string& word = words[i];
            if (word.size() > stream.size()) continue;  // not enough letters have arrived for this word
            size_t start = stream.size() - word.size();
            if (stream.compare(start, word.size(), word) == 0) return true;
        }
        return false;
    }
};
