#include <string>
using namespace std;

class Solution {
public:
    string gcdOfStrings(string str1, string str2) {
        string forward = str1 + str2;
        string backward = str2 + str1;
        if (forward != backward) {
            return "";
        }
        int a = (int)str1.size(), b = (int)str2.size();
        while (b != 0) {
            int left = a % b;
            a = b;
            b = left;
        }
        return str1.substr(0, a);
    }
};
