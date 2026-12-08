#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> canMakePaliQueries(string s, vector<vector<int>>& queries) {
        // masks[i] has bit c set when letter c has an odd count in s[0..i-1].
        vector<int> masks(s.size() + 1, 0);
        for (size_t i = 0; i < s.size(); i++) masks[i + 1] = masks[i] ^ (1 << (s[i] - 'a'));
        vector<bool> answer;
        for (const vector<int>& q : queries) {
            int odd = __builtin_popcount(masks[q[1] + 1] ^ masks[q[0]]);
            answer.push_back(odd / 2 <= q[2]);
        }
        return answer;
    }
};
