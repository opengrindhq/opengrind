#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string decodeMessage(string key, string message) {
        vector<char> plainOf(128, 0);
        char next = 'a';
        for (char ch : key) {
            // Only the first appearance of a letter sets its place. Spaces take no place.
            if (ch != ' ' && plainOf[ch] == 0) {
                plainOf[ch] = next++;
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
