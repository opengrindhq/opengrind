#include <string>
using namespace std;

class Solution {
public:
    int repeatedStringMatch(string a, string b) {
        int copies = (b.size() + a.size() - 1) / a.size();
        for (int k = copies; k <= copies + 1; k++) {
            string joined;
            for (int i = 0; i < k; i++) joined += a;
            size_t start = joined.find(b);
            if (start != string::npos) return k;
        }
        return -1;
    }
};
