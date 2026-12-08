#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    string firstLongestEvenWord(string text) {
        string best = "00";
        size_t bestLen = 0;
        istringstream in(text);
        string word;
        while (in >> word) {
            size_t n = word.size();
            if (n % 2 == 0 && n > bestLen) {
                best = word;
                bestLen = n;
            }
        }
        return best;
    }
};
