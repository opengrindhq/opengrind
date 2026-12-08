#include <vector>
using namespace std;

class Solution {
public:
    bool containsValue(vector<int>& tree, int x) {
        if (x == -1) return false;
        for (int v : tree) {
            if (v == x) return true;
        }
        return false;
    }
};
