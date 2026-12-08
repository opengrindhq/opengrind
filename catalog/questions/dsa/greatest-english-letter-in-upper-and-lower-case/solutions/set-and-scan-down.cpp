#include <string>
using namespace std;

class Solution {
public:
    string greatestLetter(string s) {
        bool seen[128] = {false};
        for (char ch : s) seen[(int)ch] = true;
        for (char upper = 'Z'; upper >= 'A'; upper--) {
            if (seen[(int)upper] && seen[(int)upper + 32]) return string(1, upper);
        }
        return "";
    }
};
