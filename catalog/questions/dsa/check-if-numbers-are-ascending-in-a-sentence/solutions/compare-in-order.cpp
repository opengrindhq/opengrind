#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    bool areNumbersAscending(string s) {
        stringstream tokens(s);
        string token;
        int previous = -1;  // smaller than every number, so the first one always passes
        while (getline(tokens, token, ' ')) {
            bool isNumber = token[0] >= '0' && token[0] <= '9';
            if (isNumber) {
                int value = stoi(token);
                if (value <= previous) return false;
                previous = value;
            }
        }
        return true;
    }
};
