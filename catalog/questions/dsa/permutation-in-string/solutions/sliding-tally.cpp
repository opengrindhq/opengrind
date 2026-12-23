#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkInclusion(string s1, string s2) {
        int size = (int)s1.size(), n = (int)s2.size();
        if (size > n) return false;
        vector<int> need(26, 0); // how many of each letter s1 has
        vector<int> have(26, 0); // how many of each letter the block has
        for (char ch : s1) need[ch - 'a']++;
        for (int end = 0; end < n; end++) {
            int start = max(0, end - size + 1);
            int length = end - start + 1; // shorter than size until the first block is full
            int entering = s2[end] - 'a';
            have[entering]++;
            if (end >= size) {
                int leaving = s2[end - size] - 'a';
                have[leaving]--;
            }
            if (length == size && have == need) return true;
        }
        return false;
    }
};
