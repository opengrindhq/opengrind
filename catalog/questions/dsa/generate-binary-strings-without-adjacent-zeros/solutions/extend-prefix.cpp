#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> validStrings(int n) {
        vector<string> result;
        string prefix;
        extend(n, prefix, result);
        return result;
    }

private:
    void extend(int n, string& prefix, vector<string>& result) {
        if ((int)prefix.size() == n) {
            result.push_back(prefix);
            return;
        }
        prefix.push_back('1');
        extend(n, prefix, result);
        prefix.pop_back();
        // A zero may start the string or follow a one, never another zero.
        if (prefix.empty() || prefix.back() == '1') {
            prefix.push_back('0');
            extend(n, prefix, result);
            prefix.pop_back();
        }
    }
};
