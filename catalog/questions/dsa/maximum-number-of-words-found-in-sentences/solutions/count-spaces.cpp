#include <vector>
#include <string>
#include <algorithm>
using namespace std;

class Solution {
public:
    int mostWordsFound(vector<string>& sentences) {
        int most = 0;
        for (const string& sentence : sentences) {
            int words = count(sentence.begin(), sentence.end(), ' ') + 1;
            most = max(most, words);
        }
        return most;
    }
};
