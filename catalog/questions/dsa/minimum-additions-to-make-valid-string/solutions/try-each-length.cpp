#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int addMinimum(string word) {
        string text;
        while (true) {
            text += "abc";  // one more block
            vector<int> spots;  // where each letter of the word lands in text
            for (int i = 0; i < (int)text.size(); i++) {
                if (spots.size() < word.size() && text[i] == word[spots.size()]) {
                    spots.push_back(i);
                }
            }
            if (spots.size() == word.size()) {
                int added = (int)text.size() - (int)word.size();
                return added;
            }
        }
    }
};
