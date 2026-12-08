#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    bool canReorderPieces(string s, string t, int k) {
        int size = s.size() / k;
        unordered_map<string, int> balance;
        for (int i = 0; i < (int)s.size(); i += size) balance[s.substr(i, size)]++;
        for (int i = 0; i < (int)t.size(); i += size) balance[t.substr(i, size)]--;
        for (auto& entry : balance) {
            if (entry.second != 0) return false;
        }
        return true;
    }
};
