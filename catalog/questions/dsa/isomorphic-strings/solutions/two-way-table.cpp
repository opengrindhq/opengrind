#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isIsomorphic(string s, string t) {
        // Stores the partner plus one, so zero means "not seen yet".
        vector<int> forward(256, 0), backward(256, 0);
        for (size_t i = 0; i < s.size(); i++) {
            int a = (unsigned char)s[i];
            int b = (unsigned char)t[i];
            if (forward[a] != 0 && forward[a] != b + 1) return false;
            if (backward[b] != 0 && backward[b] != a + 1) return false;
            forward[a] = b + 1;
            backward[b] = a + 1;
        }
        return true;
    }
};
