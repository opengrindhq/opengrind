#include <algorithm>
#include <string>
#include <utility>
using namespace std;

class Solution {
public:
    int maxNumberOfBalloons(string text) {
        int counts[26] = {0};
        for (char letter : text) {
            counts[letter - 'a']++;
        }

        const pair<char, int> word[] = {{'b', 1}, {'a', 1}, {'l', 2}, {'o', 2}, {'n', 1}};
        int copies = text.size(); // more than enough: every letter below can only lower it
        for (auto [wanted, needed] : word) {
            int have = counts[wanted - 'a'];
            int limit = have / needed; // the copies this one letter is enough for
            copies = min(copies, limit);
        }
        return copies;
    }
};
