#include <vector>
using namespace std;

class Solution {
public:
    char nextGreatestLetter(vector<char>& letters, char target) {
        for (int i = 0; i < (int)letters.size(); i++) {
            char letter = letters[i];
            if (letter > target) return letter;
        }
        return letters[0];
    }
};
