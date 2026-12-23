#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findContentChildren(vector<int>& g, vector<int>& s) {
        vector<int> needs = g;
        vector<int> sizes = s;
        sort(needs.begin(), needs.end());
        sort(sizes.begin(), sizes.end());
        int child = 0;
        for (int size : sizes) {
            if (child < (int)needs.size()) {
                int need = needs[child];
                if (size >= need) {
                    child++;
                }
            }
        }
        return child;
    }
};
