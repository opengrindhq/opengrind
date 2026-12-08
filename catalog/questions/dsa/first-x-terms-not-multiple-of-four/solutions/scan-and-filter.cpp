#include <vector>
using namespace std;

class Solution {
public:
    vector<int> firstTerms(int x) {
        vector<int> result;
        for (int n = 0; (int)result.size() < x; n++) {
            int value = 3 * n + 2;
            if (value % 4 != 0) result.push_back(value);
        }
        return result;
    }
};
