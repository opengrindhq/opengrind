#include <vector>
using namespace std;

class Solution {
public:
    int heightChecker(vector<int>& heights) {
        vector<int> tally(101, 0);
        for (int seen : heights) {
            tally[seen]++;
        }
        int mismatches = 0;
        size_t place = 0;
        for (int height = 1; height <= 100; height++) {
            for (int c = 0; c < tally[height]; c++) {
                int expected = height;
                int current = heights[place];
                if (current != expected) mismatches++;
                place++;
            }
        }
        return mismatches;
    }
};
