#include <string>
using namespace std;

class Solution {
public:
    bool checkStrings(string s1, string s2) {
        int balance[2][26] = {};
        for (size_t i = 0; i < s1.size(); i++) {
            int group = i % 2;
            int add = s1[i] - 'a';
            int take = s2[i] - 'a';
            balance[group][add]++;
            balance[group][take]--;
        }
        for (auto& counts : balance)
            for (int count : counts)
                if (count != 0) return false;
        return true;
    }
};
