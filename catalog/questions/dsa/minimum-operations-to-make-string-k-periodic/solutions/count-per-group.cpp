#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(string& s, vector<char>& letters, int k) {
        bool allowed[26] = {false};
        for (char c : letters) allowed[c - 'a'] = true;
        int n = s.size(), total = 0;
        for (int r = 0; r < k; r++) {
            int count[26] = {0};
            int size = 0;
            for (int i = r; i < n; i += k) {
                count[s[i] - 'a']++;
                size++;
            }
            int best = 0;
            for (int c = 0; c < 26; c++)
                if (allowed[c]) best = max(best, count[c]);
            int changes = size - best;
            total += changes;
        }
        return total;
    }
};
