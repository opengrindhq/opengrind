#include <vector>

using namespace std;

class Solution {
public:
    vector<int> decode(vector<int>& encoded, int first) {
        vector<int> res;
        res.reserve(encoded.size() + 1);
        res.push_back(first);
        for (int x : encoded) {
            res.push_back(res.back() ^ x);
        }
        return res;
    }
};
