#include <string>
using namespace std;

class Solution {
public:
    string gcdOfStrings(string str1, string str2) {
        if (str1 + str2 != str2 + str1) {
            return "";
        }
        int a = (int)str1.size(), b = (int)str2.size();
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return str1.substr(0, a);
    }
};
