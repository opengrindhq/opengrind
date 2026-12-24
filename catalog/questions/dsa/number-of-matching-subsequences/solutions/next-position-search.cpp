#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int numMatchingSubseq(string s, vector<string>& words) {
        // Where each letter sits in s, in order.
        vector<vector<int>> positions(26);
        for (int i = 0; i < (int)s.size(); i++) {
            positions[s[i] - 'a'].push_back(i);
        }

        int count = 0;
        for (const string& word : words) {
            int at = -1;
            bool found = true;
            for (char ch : word) {
                const vector<int>& spots = positions[ch - 'a'];
                int k = upper_bound(spots.begin(), spots.end(), at) - spots.begin();
                if (k == (int)spots.size()) {
                    found = false;
                    break;
                }
                at = spots[k];
            }
            if (found) {
                count++;
            }
        }
        return count;
    }
};
