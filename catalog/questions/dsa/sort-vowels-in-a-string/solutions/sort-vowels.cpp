#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string sortVowels(string s) {
        const string vowels = "AEIOUaeiou";
        vector<int> slots;  // the positions that hold a vowel
        string found;       // the vowel at each of those positions
        for (int i = 0; i < (int)s.size(); i++) {
            if (vowels.find(s[i]) != string::npos) {
                slots.push_back(i);
                found.push_back(s[i]);
            }
        }
        string values = found;
        sort(values.begin(), values.end());  // by character code, so uppercase comes first
        string chars = s;
        for (size_t k = 0; k < slots.size(); k++) {
            chars[slots[k]] = values[k];
        }
        return chars;
    }
};
