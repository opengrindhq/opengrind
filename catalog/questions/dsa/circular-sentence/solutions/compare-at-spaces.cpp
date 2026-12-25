#include <string>
using namespace std;

class Solution {
public:
    bool isCircularSentence(string sentence) {
        // The wrap link joins the last word back to the first. No space marks it.
        char last = sentence.back(), first = sentence.front();
        if (last != first) return false;
        // Every other link is at a space. The sentence never starts or ends with one, so both neighbours are letters.
        for (size_t i = 0; i < sentence.size(); i++) {
            if (sentence[i] == ' ') {
                char before = sentence[i - 1], after = sentence[i + 1];
                if (before != after) return false;
            }
        }
        return true;
    }
};
