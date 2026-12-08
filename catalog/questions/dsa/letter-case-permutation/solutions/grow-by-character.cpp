#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> letterCasePermutation(string s) {
        vector<string> results = {""};
        for (char ch : s) {
            vector<string> next;
            for (const string& r : results) {
                if (isalpha((unsigned char)ch)) {
                    next.push_back(r + (char)tolower((unsigned char)ch));
                    next.push_back(r + (char)toupper((unsigned char)ch));
                } else {
                    next.push_back(r + ch);
                }
            }
            results = next;
        }
        return results;
    }
};
