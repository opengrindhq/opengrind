#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    int firstSharedIndex(const string& a, const string& b) {
        unordered_set<char> bLetters;
        for (char letter : b) {
            bLetters.insert(letter);
        }
        for (int i = 0; i < (int)a.size(); i++) {
            char ch = a[i];
            bool shared = bLetters.count(ch) > 0;
            if (shared) return i;
        }
        return -1;
    }
};
