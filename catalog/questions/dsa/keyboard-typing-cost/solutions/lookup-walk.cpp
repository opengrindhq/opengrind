#include <cstdlib>
#include <string>
using namespace std;

class Solution {
public:
    int keyboardTypingCost(string keyboard, string message) {
        int pos[26];
        for (int i = 0; i < 26; i++) pos[keyboard[i] - 'a'] = i;
        int cur = 0, total = 0;
        for (char c : message) {
            int nxt = pos[c - 'a'];
            int cost = abs(nxt - cur);
            total += cost;
            cur = nxt;
        }
        return total;
    }
};
