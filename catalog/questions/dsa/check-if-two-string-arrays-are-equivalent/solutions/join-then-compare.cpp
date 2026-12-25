#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool arrayStringsAreEqual(vector<string>& word1, vector<string>& word2) {
        string text1, text2;
        for (const string& piece : word1) text1 += piece;
        for (const string& piece : word2) text2 += piece;
        bool same = text1 == text2;
        return same;
    }
};
