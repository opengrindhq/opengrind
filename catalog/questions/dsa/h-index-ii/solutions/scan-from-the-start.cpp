#include <vector>
using namespace std;

class Solution {
public:
    int hIndex(vector<int>& citations) {
        int n = (int)citations.size();
        for (int i = 0; i < n; i++) {
            int papers = n - i;  // the papers from i to the end; paper i has the fewest citations of them
            int c = citations[i];
            if (c >= papers) {
                return papers;
            }
        }
        return 0;
    }
};
