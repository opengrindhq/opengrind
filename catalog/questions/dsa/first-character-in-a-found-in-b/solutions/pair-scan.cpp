#include <string>
using namespace std;

class Solution {
public:
    int firstSharedIndex(const string& a, const string& b) {
        for (int i = 0; i < (int)a.size(); i++) {
            for (int j = 0; j < (int)b.size(); j++) {
                if (a[i] == b[j]) return i;
            }
        }
        return -1;
    }
};
