#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> goodStrings(vector<string>& strings) {
        vector<int> result;
        for (const string& s : strings) {
            set<char> distinct(s.begin(), s.end());
            result.push_back(distinct.size() % 2 == s.size() % 2 ? 1 : 0);
        }
        return result;
    }
};
