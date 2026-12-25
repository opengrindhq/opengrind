#include <vector>
#include <string>
using namespace std;

class Solution {
public:
    string firstPalindrome(vector<string>& words) {
        for (const string& word : words) {
            string backwards(word.rbegin(), word.rend());
            if (word == backwards) return word;
        }
        return "";
    }
};
