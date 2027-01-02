#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubstringWithAtMostKNormal(string s, vector<bool>& isNormal, int k) {
        int best = 0;
        for (int start = 0; start < (int)s.size(); start++) {
            int normals = 0;
            for (int end = start; end < (int)s.size(); end++) {
                if (isNormal[end]) {
                    normals++;
                    if (normals > k) break;
                }
                int length = end - start + 1;
                best = max(best, length);
            }
        }
        return best;
    }
};
