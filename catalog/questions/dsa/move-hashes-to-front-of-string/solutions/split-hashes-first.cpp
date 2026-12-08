#include <string>
using namespace std;

class Solution {
public:
    string moveHashesToFront(string text) {
        string front, rest;
        for (char c : text) {
            if (c == '#') front += c;
            else rest += c;
        }
        return front + rest;
    }
};
