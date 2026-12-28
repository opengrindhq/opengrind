#include <vector>
using namespace std;

class Solution {
public:
    int findRoot(vector<int>& encoded) {
        int total = 0;
        int i = 0;
        while (i < (int)encoded.size()) {
            int value = encoded[i];
            int count = encoded[i + 1];
            total += value;
            // Each child reference cancels one node value; the root's value is never cancelled.
            for (int j = i + 2; j < i + 2 + count; j++) {
                int child = encoded[j];
                total -= child;
            }
            i += 2 + count;
        }
        return total;
    }
};
