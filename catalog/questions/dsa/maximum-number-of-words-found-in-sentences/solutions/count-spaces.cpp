#include <vector>
#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    int mostWordsFound(vector<string>& sentences) {
        int most = 0;
        for (const string& sentence : sentences) {
            int spaces = count(sentence.begin(), sentence.end(), ' ');
            int words = spaces + 1;  // the first word has no space before it
            most = max(most, words);
        }
        return most;
    }
};
