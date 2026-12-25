#include <string>
using namespace std;

class Solution {
public:
    bool isLongPressedName(string name, string typed) {
        size_t i = 0;
        for (size_t j = 0; j < typed.size(); j++) {
            char letter = typed[j];
            bool repeats = j > 0 && typed[j - 1] == letter;
            if (i < name.size() && name[i] == letter) {
                i++;
            } else if (!repeats) {
                return false;
            }
        }
        return i == name.size();
    }
};
