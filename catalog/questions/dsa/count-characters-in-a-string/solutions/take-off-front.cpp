#include <string>
using namespace std;

class Solution {
public:
    int countCharacters(string s) {
        string rest = s;
        int count = 0;
        while (rest != "") {
            rest = rest.substr(1);  // a new string, without the first character
            count++;
        }
        return count;
    }
};
