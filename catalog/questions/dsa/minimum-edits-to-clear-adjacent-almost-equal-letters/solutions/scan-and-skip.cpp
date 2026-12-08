#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int removeAlmostEqualCharacters(string word) {
        int count = 0;
        size_t i = 1;
        while (i < word.size()) {
            if (abs(word[i] - word[i - 1]) <= 1) {
                // Change this letter to one that clashes with neither neighbor, then skip the letter after it.
                count++;
                i += 2;
            } else {
                i++;
            }
        }
        return count;
    }
};
