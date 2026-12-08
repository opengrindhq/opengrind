#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int canSortByParitySwaps(vector<int>& arr) {
        vector<int> target = arr;
        sort(target.begin(), target.end());
        for (int parity = 0; parity < 2; parity++) {
            vector<int> a, b;
            for (int x : arr) if (x % 2 == parity) a.push_back(x);
            for (int x : target) if (x % 2 == parity) b.push_back(x);
            if (a != b) return 0;
        }
        return 1;
    }
};
