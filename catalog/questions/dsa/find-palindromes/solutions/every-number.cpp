#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPalindromes(int n) {
        vector<int> result;
        for (int value = 1; value <= n; value++) {
            string text = to_string(value);
            if (text == string(text.rbegin(), text.rend())) {
                result.push_back(value);
            }
        }
        return result;
    }
};
