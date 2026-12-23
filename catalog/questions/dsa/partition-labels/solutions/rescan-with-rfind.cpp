#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> partitionLabels(string s) {
        vector<int> sizes;
        int start = 0;
        while (start < (int)s.size()) {
            int end = start;
            int i = start;
            while (i <= end) {
                // Every copy of this letter has to fall inside the piece.
                char ch = s[i];
                int last = (int)s.rfind(ch);
                end = max(end, last);
                i++;
            }
            sizes.push_back(end - start + 1);
            start = end + 1;
        }
        return sizes;
    }
};
