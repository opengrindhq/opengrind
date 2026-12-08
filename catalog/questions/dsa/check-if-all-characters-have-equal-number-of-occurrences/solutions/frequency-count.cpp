#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool areOccurrencesEqual(string s) {
        vector<int> counts(26, 0);
        for (char c : s) {
            counts[c - 'a']++;
        }
        int target = 0;
        for (int c : counts) {
            if (c > 0) {
                if (target == 0) {
                    target = c;
                } else if (c != target) {
                    return false;
                }
            }
        }
        return true;
    }
};
