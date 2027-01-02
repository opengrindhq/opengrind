#include <string>
using namespace std;

class Solution {
public:
    bool canConvertWithin(const string& a, const string& b, int k) {
        string now = b;
        int changes = 0;
        while (now != a) {
            size_t i = 0;
            while (now[i] == a[i]) i++;
            now = now.substr(0, i) + a[i] + now.substr(i + 1);
            changes++;
        }
        return changes <= k;
    }
};
