#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findAnagrams(string s, string p) {
        int size = (int)p.size(), n = (int)s.size();
        vector<int> need(26, 0); // how many of each letter p has
        for (char ch : p) need[ch - 'a']++;
        vector<int> result;
        for (int start = 0; start <= n - size; start++) {
            vector<int> have(26, 0); // how many of each letter the stretch has
            for (int place = start; place < start + size; place++) have[s[place] - 'a']++;
            if (have == need) result.push_back(start);
        }
        return result;
    }
};
