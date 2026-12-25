#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPermutation(string s) {
        int n = s.size() + 1;
        vector<int> result;
        vector<int> held;
        for (int i = 0; i < n; i++) {
            int number = i + 1;
            held.push_back(number);
            // A rise, or the end of the pattern, empties the pile: the newest number comes off first.
            if (i == n - 1 || s[i] == 'I') {
                while (!held.empty()) {
                    result.push_back(held.back());
                    held.pop_back();
                }
            }
        }
        return result;
    }
};
