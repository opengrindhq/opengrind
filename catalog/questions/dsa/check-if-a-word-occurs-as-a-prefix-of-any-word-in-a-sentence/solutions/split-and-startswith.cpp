#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    int isPrefixOfWord(string sentence, string searchWord) {
        istringstream in(sentence);
        string word;
        int number = 1;
        while (in >> word) {
            if (word.substr(0, searchWord.size()) == searchWord) {
                return number;
            }
            number++;
        }
        return -1;
    }
};
