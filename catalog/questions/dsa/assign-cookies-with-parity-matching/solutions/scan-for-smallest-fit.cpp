#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxMatched(vector<int>& g, vector<int>& s) {
        vector<int> needs = g;
        sort(needs.begin(), needs.end());
        vector<bool> used(s.size(), false);
        int count = 0;
        for (int need : needs) {
            int parity = need % 2;
            int best = -1;
            for (int j = 0; j < (int)s.size(); j++) {
                int size = s[j];
                if (!used[j] && size % 2 == parity && size >= need) {
                    if (best == -1 || size < s[best]) best = j;
                }
            }
            if (best != -1) {
                used[best] = true;
                count++;
            }
        }
        return count;
    }
};
