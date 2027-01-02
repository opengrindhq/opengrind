#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxLength(vector<string>& strings) {
        vector<int> lengths;
        for (const string& s : strings) {
            lengths.push_back((int)s.size());
        }
        vector<int> ordered = lengths;
        sort(ordered.begin(), ordered.end());
        int longest = ordered.back();  // smallest first, so the largest length is last
        return longest;
    }
};
