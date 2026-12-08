#include <string>
using namespace std;

class Solution {
public:
    bool isLongPressedName(string name, string typed) {
        size_t i = 0;
        for (size_t j = 0; j < typed.size(); j++) {
            if (i < name.size() && name[i] == typed[j]) {
                i++;
            } else if (j == 0 || typed[j - 1] != typed[j]) {
                return false;
            }
        }
        return i == name.size();
    }
};
