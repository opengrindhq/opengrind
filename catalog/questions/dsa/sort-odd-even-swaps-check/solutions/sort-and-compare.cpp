#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int canSortByParitySwaps(vector<int>& arr) {
        vector<int> target = arr;
        sort(target.begin(), target.end());
        for (int parity = 0; parity < 2; parity++) {
            vector<int> kept, wanted;
            for (int x : arr) if (x % 2 == parity) kept.push_back(x);
            for (int x : target) if (x % 2 == parity) wanted.push_back(x);
            if (kept != wanted) return 0;
        }
        return 1;
    }
};
