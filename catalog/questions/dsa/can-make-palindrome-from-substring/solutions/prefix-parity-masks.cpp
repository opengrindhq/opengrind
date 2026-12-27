#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> canMakePaliQueries(string s, vector<vector<int>>& queries) {
        // masks[i] has one bit for each letter: 1 when that letter is odd among the first i letters.
        vector<int> masks(s.size() + 1, 0);
        for (size_t i = 0; i < s.size(); i++) {
            int bit = 1 << (s[i] - 'a');
            masks[i + 1] = masks[i] ^ bit;
        }
        vector<bool> answer;
        for (const vector<int>& query : queries) {
            int left = query[0], right = query[1], k = query[2];
            int before = masks[left];
            int through = masks[right + 1];
            int differ = before ^ through;
            int odd = __builtin_popcount(differ);
            int changes = odd / 2;
            answer.push_back(changes <= k);
        }
        return answer;
    }
};
