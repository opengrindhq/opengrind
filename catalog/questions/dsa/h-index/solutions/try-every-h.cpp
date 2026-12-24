#include <vector>
using namespace std;

class Solution {
public:
    int hIndex(vector<int>& citations) {
        for (int h = citations.size(); h >= 0; h--) {
            int reached = 0;  // papers with at least h citations
            for (int c : citations) if (c >= h) reached++;
            if (reached >= h) return h;
        }
        return 0;
    }
};
