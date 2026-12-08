#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pancakeSort(vector<int>& arr) {
        vector<int> cur = arr;
        vector<int> flips;
        for (int size = (int)cur.size(); size >= 2; size--) {
            int i = find(cur.begin(), cur.end(), size) - cur.begin();
            if (i == size - 1) continue;
            if (i > 0) {
                reverse(cur.begin(), cur.begin() + (i + 1));
                flips.push_back(i + 1);
            }
            reverse(cur.begin(), cur.begin() + size);
            flips.push_back(size);
        }
        return flips;
    }
};
