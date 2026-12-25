#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    bool areAlmostEqual(string s1, string s2) {
        if (s1 == s2) return true;
        int n = (int)s1.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                string letters = s1;
                swap(letters[i], letters[j]);
                if (letters == s2) return true;
            }
        }
        return false;
    }
};
