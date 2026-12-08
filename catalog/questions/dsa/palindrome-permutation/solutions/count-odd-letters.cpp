#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool canFormPalindrome(string s) {
        unordered_set<char> unpaired;
        for (char ch : s) {
            if (unpaired.count(ch)) {
                unpaired.erase(ch);
            } else {
                unpaired.insert(ch);
            }
        }
        return unpaired.size() <= 1;
    }
};
