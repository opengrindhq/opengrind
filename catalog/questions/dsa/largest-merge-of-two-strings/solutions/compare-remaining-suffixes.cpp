#include <string>
using namespace std;

class Solution {
public:
    string largestMerge(string word1, string word2) {
        size_t i = 0, j = 0;
        string merged;
        while (i < word1.size() && j < word2.size()) {
            // The next letter comes from whichever remaining string is larger as a whole.
            if (word1.substr(i) > word2.substr(j)) merged += word1[i++];
            else merged += word2[j++];
        }
        merged += word1.substr(i);
        merged += word2.substr(j);
        return merged;
    }
};
