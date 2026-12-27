#include <vector>
using namespace std;

class Solution {
public:
    vector<int> threeEqualParts(vector<int>& arr) {
        int n = arr.size();
        vector<int> ones;
        for (int pos = 0; pos < n; pos++) {
            if (arr[pos] == 1) ones.push_back(pos);
        }
        if (ones.empty()) return {0, 2};
        if (ones.size() % 3 != 0) return {-1, -1};
        // Equal numbers hold the same number of ones, so we know which ones each part gets.
        int share = ones.size() / 3;
        int p1 = ones[0], p2 = ones[share], p3 = ones[2 * share];
        // The last part must run to the end of the list. From its first 1, it is the pattern the others must match.
        int length = n - p3;
        for (int k = 0; k < length; k++) {
            int firstBit = arr[p1 + k], secondBit = arr[p2 + k], lastBit = arr[p3 + k];
            if (firstBit != lastBit || secondBit != lastBit) return {-1, -1};
        }
        // Cut right after each copy. The zeros that follow go in front of the next part, where they change nothing.
        int i = p1 + length - 1;
        int j = p2 + length;
        return {i, j};
    }
};
