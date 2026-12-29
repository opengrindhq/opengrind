#include <algorithm>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int closestTarget(vector<string>& words, string target, int startIndex) {
        int n = words.size();
        int best = -1;
        for (int i = 0; i < n; i++) {
            if (words[i] == target) {
                int gap = abs(i - startIndex);
                int around = n - gap;
                int d = min(gap, around);
                if (best == -1 || d < best) {
                    best = d;
                }
            }
        }
        return best;
    }
};
