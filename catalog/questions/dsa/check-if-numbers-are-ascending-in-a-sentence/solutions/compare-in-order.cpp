#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    bool areNumbersAscending(string s) {
        stringstream words(s);
        string token;
        int previous = -1;
        while (getline(words, token, ' ')) {
            if (token[0] >= '0' && token[0] <= '9') {
                int value = stoi(token);
                if (value <= previous) return false;
                previous = value;
            }
        }
        return true;
    }
};
