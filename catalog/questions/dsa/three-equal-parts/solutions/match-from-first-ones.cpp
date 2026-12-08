#include <vector>
using namespace std;

class Solution {
public:
    vector<int> threeEqualParts(vector<int>& arr) {
        int n = arr.size();
        vector<int> ones;
        for (int i = 0; i < n; i++) {
            if (arr[i] == 1) ones.push_back(i);
        }
        if (ones.empty()) return {0, 2};
        if (ones.size() % 3 != 0) return {-1, -1};
        // Each part holds the same number of ones, so the cut points follow from where the ones are.
        int t = ones.size() / 3;
        int p1 = ones[0], p2 = ones[t], p3 = ones[2 * t];
        int length = n - p3;
        // The last part, from its first 1 to the end, is the pattern that the first two parts must match.
        for (int k = 0; k < length; k++) {
            if (arr[p1 + k] != arr[p3 + k] || arr[p2 + k] != arr[p3 + k]) return {-1, -1};
        }
        return {p1 + length - 1, p2 + length};
    }
};
