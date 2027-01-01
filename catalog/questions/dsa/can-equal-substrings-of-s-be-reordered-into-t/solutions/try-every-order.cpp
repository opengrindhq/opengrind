#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canReorderPieces(string s, string t, int k) {
        int size = s.size() / k;
        vector<string> pieces;
        for (int i = 0; i < (int)s.size(); i += size) pieces.push_back(s.substr(i, size));
        vector<int> order;  // positions in pieces
        for (int p = 0; p < (int)pieces.size(); p++) order.push_back(p);
        do {
            string joined;
            for (int p : order) joined += pieces[p];
            if (joined == t) return true;
        } while (next_permutation(order.begin(), order.end()));
        return false;
    }
};
