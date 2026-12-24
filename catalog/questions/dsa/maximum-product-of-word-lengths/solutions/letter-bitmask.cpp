#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(vector<string>& words) {
        int n = words.size();
        vector<int> masks(n, 0);
        for (int i = 0; i < n; i++) {
            int mask = 0;
            for (char ch : words[i]) {
                mask |= 1 << (ch - 'a');
            }
            masks[i] = mask;
        }
        int best = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int left = masks[i];
                int right = masks[j];
                int both = left & right;
                if (both == 0) {
                    int score = (int)(words[i].size() * words[j].size());
                    best = max(best, score);
                }
            }
        }
        return best;
    }
};
