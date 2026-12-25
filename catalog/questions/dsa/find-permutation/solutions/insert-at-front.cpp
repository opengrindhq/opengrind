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
            // The newest number goes to the front, so the list always falls. Every held number moves along one place.
            held.insert(held.begin(), number);
            if (i == n - 1 || s[i] == 'I') {
                // A rise, or the end of the pattern, lets the list be written from its front.
                for (int value : held) {
                    result.push_back(value);
                }
                held.clear();
            }
        }
        return result;
    }
};
