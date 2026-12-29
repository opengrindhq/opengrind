#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> reverseStrings(vector<string>& strings) {
        vector<string> result;
        for (const string& s : strings) {
            string built;
            for (char ch : s) built.insert(built.begin(), ch);
            result.push_back(built);
        }
        return result;
    }
};
