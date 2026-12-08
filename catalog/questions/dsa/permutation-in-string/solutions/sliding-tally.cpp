#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkInclusion(string s1, string s2) {
        int size = (int)s1.size(), n = (int)s2.size();
        if (size > n) return false;
        vector<int> need(26, 0), have(26, 0);
        for (char ch : s1) need[ch - 'a']++;
        for (int i = 0; i < n; i++) {
            have[s2[i] - 'a']++;
            if (i >= size) have[s2[i - size] - 'a']--;
            if (i >= size - 1 && have == need) return true;
        }
        return false;
    }
};
