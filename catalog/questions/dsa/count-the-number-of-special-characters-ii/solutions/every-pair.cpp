#include <cctype>
#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfSpecialChars(string word) {
        vector<int> smalls, capitals;
        for (int i = 0; i < (int)word.size(); i++) {
            if (word[i] >= 'a' && word[i] <= 'z') {
                smalls.push_back(i);
            } else {
                capitals.push_back(i);
            }
        }
        set<char> paired, broken;
        for (int small : smalls) {
            char letter = word[small];
            for (int capital : capitals) {
                int gap = 0;  // stays 0 when the two are different letters
                if (tolower((unsigned char)word[capital]) == letter) {
                    gap = capital - small;
                    paired.insert(letter);
                }
                if (gap < 0) broken.insert(letter);
            }
        }
        return (int)paired.size() - (int)broken.size();
    }
};
