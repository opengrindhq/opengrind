#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxDeleteOperations(string s) {
        int most = mostFrom(s);
        return most;
    }

private:
    int mostFrom(string left) {
        int best = 1;  // delete everything that is left
        for (int size = 1; size <= (int)left.size() / 2; size++) {
            string block = left.substr(0, size);
            if (block == left.substr(size, size)) {
                string rest = left.substr(size);
                int after = mostFrom(rest);
                best = max(best, 1 + after);
            }
        }
        return best;
    }
};
