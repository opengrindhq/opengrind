#include <string>
using namespace std;

class Solution {
public:
    int minimizedStringLength(string s) {
        int i = 0;
        while (i < (int)s.size()) {
            char letter = s[i];
            // Look for the nearest copy of this letter to the left.
            int j = i - 1;
            while (j >= 0 && s[j] != letter) {
                j--;
            }
            if (j >= 0) {
                s.erase(j, 1);  // delete it: position i now holds the next letter
            } else {
                i++;
            }
        }
        return (int)s.size();
    }
};
