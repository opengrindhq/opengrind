#include <string>
using namespace std;

class Solution {
public:
    int minSteps(string s, string t) {
        int need[26] = {0};
        for (char ch : s) need[ch - 'a']++;
        for (char ch : t) need[ch - 'a']--;
        int steps = 0;
        for (int x : need) {
            if (x > 0) steps += x;
        }
        return steps;
    }
};
