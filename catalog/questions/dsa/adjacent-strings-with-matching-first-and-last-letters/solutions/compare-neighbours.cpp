#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> matchingEnds(vector<string>& words) {
        vector<bool> result;
        for (size_t i = 0; i + 1 < words.size(); i++) {
            const string& a = words[i];
            const string& b = words[i + 1];
            result.push_back(a.front() == b.front() && a.back() == b.back());
        }
        return result;
    }
};
