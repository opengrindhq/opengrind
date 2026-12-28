#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> decode(vector<int>& encoded) {
        int n = encoded.size() + 1;
        for (int first = 1; first <= n; first++) {
            vector<int> perm = {first};
            for (int value : encoded) perm.push_back(perm.back() ^ value);
            vector<int> ordered = perm;
            sort(ordered.begin(), ordered.end());
            bool fits = true;
            for (int i = 0; i < n; i++) {
                if (ordered[i] != i + 1) fits = false;
            }
            if (fits) return perm;
        }
        return {};
    }
};
