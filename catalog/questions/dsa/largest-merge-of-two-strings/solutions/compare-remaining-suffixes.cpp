#include <string>
using namespace std;

class Solution {
public:
    string largestMerge(string word1, string word2) {
        size_t i = 0, j = 0;
        string merged;
        while (i < word1.size() && j < word2.size()) {
            // What is left of each word. The larger one, as a whole string, gives the next letter.
            string rest1 = word1.substr(i);
            string rest2 = word2.substr(j);
            if (rest1 > rest2) merged += word1[i++];
            else merged += word2[j++];
        }
        string leftover = word1.substr(i) + word2.substr(j);
        merged += leftover;
        return merged;
    }
};
