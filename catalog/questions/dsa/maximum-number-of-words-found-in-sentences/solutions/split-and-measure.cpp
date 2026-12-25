#include <vector>
#include <string>
#include <sstream>
#include <algorithm>
using namespace std;

class Solution {
public:
    int mostWordsFound(vector<string>& sentences) {
        int most = 0;
        for (const string& sentence : sentences) {
            vector<string> pieces;  // a new list, one item for each word
            stringstream reader(sentence);
            string piece;
            while (reader >> piece) pieces.push_back(piece);
            int words = pieces.size();
            most = max(most, words);
        }
        return most;
    }
};
