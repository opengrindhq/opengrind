#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int getLastMoment(int n, vector<int>& left, vector<int>& right) {
        // Each ant falls at its own distance from the end it walks towards.
        int last = 0;
        for (int x : left) {
            last = max(last, x);
        }
        for (int x : right) {
            last = max(last, n - x);
        }
        return last;
    }
};
