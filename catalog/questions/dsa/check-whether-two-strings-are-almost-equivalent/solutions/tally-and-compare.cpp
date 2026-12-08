#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    bool checkAlmostEquivalent(string word1, string word2) {
        int counts[26] = {0};
        for (char ch : word1) counts[ch - 'a']++;
        for (char ch : word2) counts[ch - 'a']--;
        for (int c : counts) {
            if (abs(c) > 3) return false;
        }
        return true;
    }
};
