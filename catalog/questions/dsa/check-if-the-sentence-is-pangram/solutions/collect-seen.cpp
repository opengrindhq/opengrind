#include <string>
using namespace std;

class Solution {
public:
    bool checkIfPangram(string sentence) {
        bool seen[26] = {false};
        int count = 0;
        for (char c : sentence) {
            int k = c - 'a';
            if (!seen[k]) {
                seen[k] = true;
                count++;
            }
        }
        return count == 26;
    }
};
