#include <string>
using namespace std;

class Solution {
public:
    bool checkIfPangram(string sentence) {
        bool seen[26] = {false};
        int count = 0;
        for (char letter : sentence) {
            int slot = letter - 'a';
            if (!seen[slot]) {
                seen[slot] = true;
                count++;
            }
        }
        return count == 26;
    }
};
