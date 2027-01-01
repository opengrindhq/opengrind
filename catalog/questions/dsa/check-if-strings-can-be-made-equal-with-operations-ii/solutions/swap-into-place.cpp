#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    bool checkStrings(string s1, string s2) {
        string letters = s2;
        for (size_t i = 0; i < s1.size(); i++) {
            char wanted = s1[i];
            size_t found = i;
            while (found < letters.size() && letters[found] != wanted) found += 2;
            if (found >= letters.size()) return false;
            swap(letters[i], letters[found]);
        }
        return true;
    }
};
