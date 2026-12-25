#include <algorithm>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> diStringMatch(string s) {
        int n = s.size();
        vector<int> perm(n + 1);
        iota(perm.begin(), perm.end(), 0);
        do {
            int i = 0;  // the first letter this order breaks
            while (i < n && (perm[i] < perm[i + 1]) == (s[i] == 'I')) i++;
            if (i == n) return perm;
        } while (next_permutation(perm.begin(), perm.end()));
        return {};
    }
};
