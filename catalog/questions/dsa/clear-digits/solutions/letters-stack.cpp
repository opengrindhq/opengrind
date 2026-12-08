#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string clearDigits(string s) {
        string standing;
        for (char ch : s) {
            if (isdigit((unsigned char)ch)) {
                standing.pop_back();
            } else {
                standing.push_back(ch);
            }
        }
        return standing;
    }
};
