#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string transformString(string s, int k) {
        int n = s.size();
        vector<int> counts(26, 0);
        int end = min(k, n);
        for (int i = 0; i < end; i++) counts[s[i] - 'a']++;
        string out;
        while ((int)out.size() < n) {
            int j = 0;
            while (counts[j] == 0) j++;
            char letter = static_cast<char>('a' + j);
            counts[j]--;
            out.push_back(letter);
            if (end < n) {
                char joined = s[end];
                counts[joined - 'a']++;
                end++;
            }
        }
        return out;
    }
};
