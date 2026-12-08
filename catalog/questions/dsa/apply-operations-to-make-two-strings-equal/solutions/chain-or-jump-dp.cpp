#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(string s1, string s2, int x) {
        vector<int> diffs;
        for (int i = 0; i < (int)s1.size(); i++) {
            if (s1[i] != s2[i]) diffs.push_back(i);
        }
        int k = (int)diffs.size();
        if (k % 2 == 1) return -1;
        vector<int> saving(k + 1, 0);
        for (int j = 2; j <= k; j++) {
            int gain = x - (diffs[j - 1] - diffs[j - 2]);
            saving[j] = max(saving[j - 1], saving[j - 2] + max(0, gain));
        }
        return (k / 2) * x - saving[k];
    }
};
