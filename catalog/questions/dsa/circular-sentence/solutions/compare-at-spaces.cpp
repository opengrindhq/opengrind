#include <string>
using namespace std;

class Solution {
public:
    bool isCircularSentence(string sentence) {
        // The wrap-around link between the last and first letters is not beside a space.
        if (sentence.front() != sentence.back()) return false;
        // The sentence has no leading or trailing spaces, so every space has a letter on each side.
        for (size_t i = 0; i < sentence.size(); i++) {
            if (sentence[i] == ' ' && sentence[i - 1] != sentence[i + 1]) return false;
        }
        return true;
    }
};
