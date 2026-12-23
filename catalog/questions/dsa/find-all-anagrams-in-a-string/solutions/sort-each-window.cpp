#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findAnagrams(string s, string p) {
        int size = (int)p.size(), n = (int)s.size();
        string target = p;
        sort(target.begin(), target.end());
        vector<int> result;
        for (int start = 0; start <= n - size; start++) {
            string stretch = s.substr(start, size);
            sort(stretch.begin(), stretch.end());
            if (stretch == target) result.push_back(start);
        }
        return result;
    }
};
