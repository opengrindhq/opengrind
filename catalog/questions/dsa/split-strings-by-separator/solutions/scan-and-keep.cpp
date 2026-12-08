#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> splitWordsBySeparator(vector<string>& words, char separator) {
        vector<string> result;
        for (const string& word : words) {
            string piece;
            for (char ch : word) {
                if (ch == separator) {
                    if (!piece.empty()) result.push_back(piece);
                    piece.clear();
                } else {
                    piece += ch;
                }
            }
            if (!piece.empty()) result.push_back(piece);
        }
        return result;
    }
};
