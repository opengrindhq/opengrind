#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int getLastMoment(int n, vector<int>& left, vector<int>& right) {
        // Each ant falls at its own distance from the end it walks towards.
        int last = 0;
        for (int x : left) {
            int fall = x;
            last = max(last, fall);
        }
        for (int x : right) {
            int fall = n - x;
            last = max(last, fall);
        }
        return last;
    }
};
