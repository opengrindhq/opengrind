#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> generatePalindromes(string s) {
        set<string> found;
        walk(s, "", found);
        return vector<string>(found.begin(), found.end());
    }

private:
    void walk(const string& rest, const string& chosen, set<string>& found) {
        if (rest.empty()) {
            string backwards(chosen.rbegin(), chosen.rend());
            if (chosen == backwards) found.insert(chosen);
            return;
        }
        for (size_t i = 0; i < rest.size(); i++) {
            walk(rest.substr(0, i) + rest.substr(i + 1), chosen + rest[i], found);
        }
    }
};
