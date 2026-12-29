#include <string>
#include <vector>
using namespace std;

class Solution {
    bool isVowel(char letter) {
        return string("aeiou").find(letter) != string::npos;
    }

public:
    int minRepairCost(string s, string t) {
        int n = s.size();
        vector<bool> sVowel(n), tVowel(n);
        for (int i = 0; i < n; i++) {
            sVowel[i] = isVowel(s[i]);
            tVowel[i] = isVowel(t[i]);
        }
        string repaired = s;
        vector<int> cost(n, -1);      // cost[i]: what replacing s[i] costs, -1 while it waits for a partner
        vector<bool> used(n, false);  // used[j]: a letter of s already turns into t[j]
        int total = 0;
        for (int price = 0; price < 3; price++) {  // equal letters, then a vowel with a consonant, then the rest
            for (int i = 0; i < n; i++) {
                if (cost[i] != -1) continue;
                int partner = -1;
                for (int j = 0; j < n; j++) {
                    if (used[j]) continue;
                    int pairCost = s[i] == t[j] ? 0 : sVowel[i] != tVowel[j] ? 1 : 2;
                    if (pairCost == price) {
                        partner = j;
                        break;
                    }
                }
                if (partner >= 0) {
                    used[partner] = true;
                    repaired[i] = t[partner];
                    cost[i] = price;
                    total += price;
                }
            }
        }
        return total;
    }
};
