#include <vector>
using namespace std;

class Solution {
public:
    vector<int> decode(vector<int>& encoded) {
        int n = encoded.size() + 1;
        int total = 0;
        for (int v = 1; v <= n; v++) total ^= v;
        int odd = 0;
        for (int i = 1; i < n - 1; i += 2) odd ^= encoded[i];
        int first = total ^ odd;
        vector<int> perm = {first};
        for (int x : encoded) {
            int previous = perm.back();
            int value = previous ^ x;
            perm.push_back(value);
        }
        return perm;
    }
};
