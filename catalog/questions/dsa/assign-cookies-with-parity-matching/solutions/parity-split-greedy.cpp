#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxMatched(vector<int>& g, vector<int>& s) {
        vector<int> needs = g, sizes = s;
        sort(needs.begin(), needs.end());
        sort(sizes.begin(), sizes.end());

        // Place 0 holds the even ones, place 1 the odd ones, each from smallest to largest.
        vector<vector<int>> kids(2), cookies(2);
        for (int need : needs) kids[need % 2].push_back(need);
        for (int size : sizes) cookies[size % 2].push_back(size);

        vector<int> fed(2, 0);
        for (int parity = 0; parity < 2; parity++) {
            for (int size : cookies[parity]) {
                if (fed[parity] == (int)kids[parity].size()) break;  // every child in this group has a cookie
                int need = kids[parity][fed[parity]];  // the waiting child who needs least
                if (size >= need) fed[parity]++;
            }
        }
        return fed[0] + fed[1];
    }
};
