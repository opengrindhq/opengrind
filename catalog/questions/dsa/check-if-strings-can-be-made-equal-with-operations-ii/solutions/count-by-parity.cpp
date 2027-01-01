#include <string>
using namespace std;

class Solution {
public:
    bool checkStrings(string s1, string s2) {
        int balance[2][26] = {};
        for (size_t i = 0; i < s1.size(); i++) {
            int group = i % 2;
            balance[group][s1[i] - 'a']++;
            balance[group][s2[i] - 'a']--;
        }
        for (auto& counts : balance)
            for (int count : counts)
                if (count != 0) return false;
        return true;
    }
};
