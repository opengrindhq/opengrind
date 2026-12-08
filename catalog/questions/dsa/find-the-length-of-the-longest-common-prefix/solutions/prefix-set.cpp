#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int longestCommonPrefix(vector<int>& arr1, vector<int>& arr2) {
        // Every prefix of every number in arr1.
        unordered_set<int> prefixes;
        for (int x : arr1)
            for (int v = x; v > 0; v /= 10) prefixes.insert(v);

        int best = 0;
        for (int y : arr2) {
            int digits = 0;
            for (int t = y; t > 0; t /= 10) digits++;
            int v = y;
            for (int length = digits; length > best; length--) {
                if (prefixes.count(v)) {
                    best = length;
                    break;
                }
                v /= 10;
            }
        }
        return best;
    }
};
