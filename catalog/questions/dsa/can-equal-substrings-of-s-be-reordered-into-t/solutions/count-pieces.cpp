#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool canReorderPieces(string s, string t, int k) {
        int size = s.size() / k;
        vector<string> piecesOfS, piecesOfT;
        for (int i = 0; i < (int)s.size(); i += size) piecesOfS.push_back(s.substr(i, size));
        for (int i = 0; i < (int)t.size(); i += size) piecesOfT.push_back(t.substr(i, size));
        unordered_map<string, int> balance;
        for (const string& piece : piecesOfS) balance[piece]++;
        for (const string& piece : piecesOfT) balance[piece]--;
        for (const auto& entry : balance) {
            if (entry.second != 0) return false;
        }
        return true;
    }
};
