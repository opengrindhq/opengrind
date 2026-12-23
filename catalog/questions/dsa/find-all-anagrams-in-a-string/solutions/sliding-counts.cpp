#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findAnagrams(string s, string p) {
        vector<int> result;
        int size = (int)p.size(), n = (int)s.size();
        if (size > n) return result;
        vector<int> need(26, 0); // how many of each letter p has
        vector<int> have(26, 0); // how many of each letter the stretch has
        for (char ch : p) need[ch - 'a']++;
        for (int end = 0; end < n; end++) {
            int start = max(0, end - size + 1);
            int length = end - start + 1; // shorter than size until the first stretch is full
            int entering = s[end] - 'a';
            have[entering]++;
            if (end >= size) {
                int leaving = s[end - size] - 'a';
                have[leaving]--;
            }
            if (length == size && have == need) result.push_back(start);
        }
        return result;
    }
};
