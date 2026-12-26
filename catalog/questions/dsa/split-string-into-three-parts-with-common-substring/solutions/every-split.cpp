#include <string>
using namespace std;

class Solution {
    bool inside(const string& piece, const string& other) {
        return other.find(piece) != string::npos;
    }

public:
    bool canSplit(string s) {
        int n = s.size();
        for (int i = 1; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                string front = s.substr(0, i), middle = s.substr(i, j - i), back = s.substr(j);
                if ((inside(front, middle) && inside(front, back)) ||
                    (inside(middle, front) && inside(middle, back)) ||
                    (inside(back, front) && inside(back, middle))) {
                    return true;
                }
            }
        }
        return false;
    }
};
