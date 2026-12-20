#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isAnagram(string s, string t) {
        vector<int> tally(26, 0); // one slot for each letter, a to z
        for (char letter : s) {
            int slot = letter - 'a';
            tally[slot]++; // s has one more of this letter
        }
        for (char letter : t) {
            int slot = letter - 'a';
            tally[slot]--; // t takes one of this letter back
        }
        for (int count : tally) {
            if (count != 0) {
                return false;
            }
        }
        return true;
    }
};
