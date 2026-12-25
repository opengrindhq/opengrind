#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string decodeMessage(string key, string message) {
        vector<char> plainOf(128, 0);
        char next = 'a';
        for (char keyCh : key) {
            // Only the first appearance of a letter gets a plain letter. Repeats and spaces get none.
            if (keyCh != ' ' && plainOf[keyCh] == 0) {
                plainOf[keyCh] = next++;
            }
        }
        for (char& ch : message) {
            if (ch != ' ') {
                ch = plainOf[ch];
            }
        }
        return message;
    }
};
