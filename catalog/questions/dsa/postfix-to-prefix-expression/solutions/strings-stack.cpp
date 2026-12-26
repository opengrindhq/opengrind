#include <cctype>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string postfixToPrefix(string expr) {
        vector<string> pieces;
        for (char ch : expr) {
            if (isalpha((unsigned char)ch)) {
                pieces.push_back(string(1, ch));
            } else {
                string right = pieces.back();
                pieces.pop_back();
                string left = pieces.back();
                pieces.pop_back();
                pieces.push_back(ch + left + right);
            }
        }
        return pieces.back();
    }
};
