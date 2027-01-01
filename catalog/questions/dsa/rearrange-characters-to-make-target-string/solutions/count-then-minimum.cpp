#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int rearrangeCharacters(string s, string target) {
        vector<int> supply(26, 0); // how many of each letter s has
        for (char letter : s) supply[letter - 'a']++;
        vector<int> need(26, 0); // how many of each letter one copy uses
        for (char letter : target) need[letter - 'a']++;

        int best = (int)s.size(); // never too low: each letter below can only lower it
        for (int wanted = 0; wanted < 26; wanted++) {
            if (need[wanted] == 0) continue; // the target doesn't use this letter
            int have = supply[wanted];
            int limit = have / need[wanted]; // the copies this one letter is enough for
            best = min(best, limit);
        }
        return best;
    }
};
