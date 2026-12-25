#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestCommonPrefix(vector<int>& arr1, vector<int>& arr2) {
        // Store the prefixes of each arr1 number, longest first.
        unordered_set<int> prefixes;
        for (int x : arr1)
            for (int prefix = x; prefix > 0; prefix /= 10) prefixes.insert(prefix);

        // Look up the prefixes of each arr2 number, longest first, while they can still beat best.
        int best = 0;
        for (int y : arr2) {
            int digits = 0;
            for (int t = y; t > 0; t /= 10) digits++;
            int prefix = y;
            for (int length = digits; length > best; length--) {
                if (prefixes.count(prefix)) {
                    best = length;
                    break;
                }
                prefix /= 10;
            }
        }
        return best;
    }
};
