#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isAnagram(string s, string t) {
        vector<int> tally(26, 0);
        for (char letter : s) {
            tally[letter - 'a']++;
        }
        for (char letter : t) {
            tally[letter - 'a']--;
        }
        for (int count : tally) {
            if (count != 0) {
                return false;
            }
        }
        return true;
    }
};
