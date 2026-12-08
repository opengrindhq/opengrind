#include <string>
using namespace std;

class Solution {
public:
    string interpret(string command) {
        string out;
        size_t i = 0;
        while (i < command.size()) {
            if (command[i] == 'G') {
                out += 'G';
                i += 1;
            } else if (command[i + 1] == ')') {
                out += 'o';
                i += 2;
            } else {
                out += "al";
                i += 4;
            }
        }
        return out;
    }
};
