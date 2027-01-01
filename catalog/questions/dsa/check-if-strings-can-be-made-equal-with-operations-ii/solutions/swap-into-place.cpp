#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    bool checkStrings(string s1, string s2) {
        string letters = s2;
        for (size_t i = 0; i < s1.size(); i++) {
            char wanted = s1[i];
            size_t look = i;
            while (look < letters.size() && letters[look] != wanted) look += 2;
            if (look >= letters.size()) return false;
            swap(letters[i], letters[look]);
        }
        return true;
    }
};
