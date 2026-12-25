#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canChange(string start, string target) {
        int n = target.size();
        // The cells of start that hold a piece, from left to right.
        vector<int> starts;
        for (int idx = 0; idx < n; idx++) {
            if (start[idx] != '_') starts.push_back(idx);
        }
        for (int k = 0; k < (int)starts.size(); k++) {
            int i = starts[k];
            // Scan target from the front for the piece with the same number.
            int seen = -1, j = -1;
            for (int idx = 0; idx < n; idx++) {
                if (target[idx] != '_') {
                    seen++;
                    if (seen == k) {
                        j = idx;
                        break;
                    }
                }
            }
            char piece = start[i];
            if (j == -1 || piece != target[j]) return false;
            // An L can only move left and an R can only move right.
            if (piece == 'L' && i < j) return false;
            if (piece == 'R' && i > j) return false;
        }
        int pieces = 0;
        for (char ch : target) {
            if (ch != '_') pieces++;
        }
        return pieces == (int)starts.size();
    }
};
