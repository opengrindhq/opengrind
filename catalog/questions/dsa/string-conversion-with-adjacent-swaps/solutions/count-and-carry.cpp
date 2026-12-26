#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canConvert(string a, string b, int k) {
        vector<int> countA(26, 0), countB(26, 0);
        for (char ch : a) countA[ch - 'a']++;
        for (char ch : b) countB[ch - 'a']++;
        int raised = 0;
        for (int c = 0; c < 26; c++) {
            int need = countB[c];
            int have = countA[c] + raised;
            if (have < need) return false;
            int surplus = have - need;
            if (c == 25) return surplus == 0;
            if (surplus % k != 0) return false;
            raised = surplus;
        }
        return true;
    }
};
