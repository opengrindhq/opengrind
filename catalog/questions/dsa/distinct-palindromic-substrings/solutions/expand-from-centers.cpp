#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> palindromicSubstrings(string s) {
        set<string> found;
        int n = s.size();
        for (int center = 0; center < 2 * n - 1; center++) {
            int left = center / 2;
            int right = left + center % 2;
            while (left >= 0 && right < n && s[left] == s[right]) {
                found.insert(s.substr(left, right - left + 1));
                left--;
                right++;
            }
        }
        return vector<string>(found.begin(), found.end());
    }
};
