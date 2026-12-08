#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubstringWithAtMostKNormal(string s, vector<bool>& isNormal, int k) {
        int left = 0, normals = 0, best = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            if (isNormal[right]) normals++;
            while (normals > k) {
                if (isNormal[left]) normals--;
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
