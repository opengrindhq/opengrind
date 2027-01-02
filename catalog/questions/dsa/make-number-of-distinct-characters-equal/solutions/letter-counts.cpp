#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isItPossible(string word1, string word2) {
        vector<int> count1(26, 0), count2(26, 0);
        for (char ch : word1) count1[ch - 'a']++;
        for (char ch : word2) count2[ch - 'a']++;
        int distinct1 = 0, distinct2 = 0;
        for (int c = 0; c < 26; c++) {
            if (count1[c] > 0) distinct1++;
            if (count2[c] > 0) distinct2++;
        }
        for (int out1 = 0; out1 < 26; out1++) {
            if (count1[out1] == 0) continue;
            for (int out2 = 0; out2 < 26; out2++) {
                if (count2[out2] == 0) continue;
                int lost1 = 0, gained1 = 0, lost2 = 0, gained2 = 0;
                if (out1 != out2) {
                    if (count1[out1] == 1) lost1 = 1;
                    if (count1[out2] == 0) gained1 = 1;
                    if (count2[out2] == 1) lost2 = 1;
                    if (count2[out1] == 0) gained2 = 1;
                }
                int new1 = distinct1 - lost1 + gained1;
                int new2 = distinct2 - lost2 + gained2;
                if (new1 == new2) return true;
            }
        }
        return false;
    }
};
