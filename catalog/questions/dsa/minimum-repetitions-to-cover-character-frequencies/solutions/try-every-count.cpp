#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minRepeats(string s, int n) {
        vector<int> freq(26, 0);
        for (char ch : s) freq[ch - 'a']++;
        vector<int> counts;
        for (int c : freq) {
            if (c > 0) counts.push_back(c);
        }
        int x = 1;
        while (true) {
            // With x equal copies, one copy needs each letter's count divided by x, rounded up.
            long long length = 0;
            for (int c : counts) {
                int share = (c + x - 1) / x;
                length += share;
            }
            if (length <= n) return x;
            x++;
        }
    }
};
