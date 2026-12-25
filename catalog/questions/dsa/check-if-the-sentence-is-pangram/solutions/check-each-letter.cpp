#include <string>
using namespace std;

class Solution {
public:
    bool checkIfPangram(string sentence) {
        for (char letter = 'a'; letter <= 'z'; letter++) {
            if (sentence.find(letter) == string::npos) {
                return false;
            }
        }
        return true;
    }
};
